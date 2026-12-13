using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Admin;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Upravljanje korisnicima za Admina (PLAN 9.2, 10.2, D54): popis s pretragom, promjena uloge i
/// (de)aktivacija. Svaka stvarna promjena mijenja security stamp, pa stari kolačić prestaje
/// vrijediti unutar minute (ValidationInterval) i korisnik je odjavljen. Tko smije, određuje
/// [Authorize(Roles)] na kontroleru.
/// </summary>
public sealed class UserAdminService(AppDbContext db, UserManager<AppUser> userManager)
{
    /// <summary>Po imenu, pa e-mailu; pretraga po dijelu e-maila ili imena.</summary>
    public async Task<PagedResponse<AdminUserResponse>> GetPageAsync(AdminUserFilter filter)
    {
        var users = UsersWithRole();
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            // MySQL uspoređuje tekst bez razlike velikih i malih slova (zadana kolacija), kao kod zadataka.
            var search = filter.Search.Trim();
            users = users.Where(u => u.Email.Contains(search) || u.DisplayName.Contains(search));
        }

        var totalCount = await users.CountAsync();
        var items = await users
            .OrderBy(u => u.DisplayName).ThenBy(u => u.Email).ThenBy(u => u.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(u => u.ToResponse())
            .ToListAsync();
        return new PagedResponse<AdminUserResponse>(items, filter.Page, filter.PageSize, totalCount);
    }

    /// <summary>Zamjenjuje ulogu (točno jedna uloga, 10.2). Ista uloga: 200 bez promjene i bez odjave.</summary>
    public async Task<ServiceResult<AdminUserResponse>> ChangeRoleAsync(
        string actingUserId, string userId, ChangeRoleRequest request)
    {
        var newRole = request.Role!;
        if (!UserAdminRules.IsKnownRole(newRole))
        {
            return ServiceResult<AdminUserResponse>.Invalid(
                nameof(ChangeRoleRequest.Role), "Role must be Student, Urednik or Admin.");
        }

        // Provjera "barem jedan aktivan Admin" i promjena u istoj transakciji. Dva Admina koja
        // istovremeno degradiraju jedan drugoga nisu zaštićena (nema zaključavanja), D54.
        await using var transaction = await db.Database.BeginTransactionAsync();
        var current = await FindAsync(userId);
        if (current is null)
        {
            return ServiceResult<AdminUserResponse>.NotFound();
        }
        if (current.Role == newRole)
        {
            return ServiceResult<AdminUserResponse>.Ok(current.ToResponse()); // nije promjena: bez brojanja i odjave
        }
        var conflict = UserAdminRules.CheckRoleChange(
            actingUserId == userId, current.Role, newRole, current.IsActive, await CountActiveAdminsAsync());
        if (conflict is not null)
        {
            return ServiceResult<AdminUserResponse>.Conflict(conflict);
        }

        var user = await userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException($"User {userId} disappeared during the transaction.");
        EnsureSucceeded(await userManager.RemoveFromRoleAsync(user, current.Role));
        EnsureSucceeded(await userManager.AddToRoleAsync(user, newRole));
        EnsureSucceeded(await userManager.UpdateSecurityStampAsync(user)); // stari kolačić prestaje vrijediti
        await transaction.CommitAsync();
        current.Role = newRole;
        return ServiceResult<AdminUserResponse>.Ok(current.ToResponse());
    }

    /// <summary>Aktivira ili deaktivira korisnika. Ista vrijednost: 200 bez promjene i bez odjave.</summary>
    public async Task<ServiceResult<AdminUserResponse>> ChangeActiveAsync(
        string actingUserId, string userId, ChangeActiveRequest request)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var current = await FindAsync(userId);
        if (current is null)
        {
            return ServiceResult<AdminUserResponse>.NotFound();
        }
        if (current.IsActive == request.IsActive)
        {
            return ServiceResult<AdminUserResponse>.Ok(current.ToResponse()); // nije promjena: bez brojanja i odjave
        }
        var conflict = UserAdminRules.CheckActiveChange(
            actingUserId == userId, current.Role, current.IsActive, request.IsActive, await CountActiveAdminsAsync());
        if (conflict is not null)
        {
            return ServiceResult<AdminUserResponse>.Conflict(conflict);
        }

        var user = await userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException($"User {userId} disappeared during the transaction.");
        user.IsActive = request.IsActive;
        // UpdateSecurityStampAsync sprema cijelog korisnika (i IsActive) uz novi stamp.
        EnsureSucceeded(await userManager.UpdateSecurityStampAsync(user));
        await transaction.CommitAsync();
        current.IsActive = request.IsActive;
        return ServiceResult<AdminUserResponse>.Ok(current.ToResponse());
    }

    // --- pomoćne metode ---

    /// <summary>
    /// Korisnici s ulogom, spojeni preko tablice uloga (JOIN). Svaki korisnik ima točno jednu ulogu
    /// (10.2); Oracleov provider ne prevodi podupit u Selectu (5.1), pa se uloga spaja, ne dohvaća podupitom.
    /// Oslanja se na to pravilo (čuvaju ga registracija u transakciji i seeder): korisnik bez uloge se
    /// ne bi vidio na popisu (PATCH bi dao 404), a korisnik s dvije uloge bio bi na popisu dvaput
    /// (PATCH bi dao 500 iz SingleOrDefault).
    /// UserRow ima svojstva s inicijalizacijom (ne konstruktor), pa EF i nakon projekcije zna filtrirati
    /// i sortirati po njima (Where, OrderBy) u SQL-u.
    /// </summary>
    private IQueryable<UserRow> UsersWithRole() =>
        from user in db.Users.AsNoTracking()
        join userRole in db.UserRoles on user.Id equals userRole.UserId
        join role in db.Roles on userRole.RoleId equals role.Id
        select new UserRow
        {
            Id = user.Id,
            Email = user.Email!,
            DisplayName = user.DisplayName,
            Role = role.Name!,
            IsActive = user.IsActive,
            CreatedAtUtc = user.CreatedAtUtc,
        };

    private Task<UserRow?> FindAsync(string userId) =>
        UsersWithRole().SingleOrDefaultAsync(u => u.Id == userId);

    private Task<int> CountActiveAdminsAsync() =>
        UsersWithRole().CountAsync(u => u.Role == Roles.Admin && u.IsActive);

    // Neuspjeh ovdje (npr. uloga ne postoji u bazi) je greška sustava (500), ne korisnikova.
    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Code)));
        }
    }

    /// <summary>Red upita: korisnik i naziv njegove uloge.</summary>
    private sealed class UserRow
    {
        public required string Id { get; init; }
        public required string Email { get; init; }
        public required string DisplayName { get; init; }
        public required string Role { get; set; }
        public required bool IsActive { get; set; }
        public required DateTime CreatedAtUtc { get; init; }

        public AdminUserResponse ToResponse() => new(Id, Email, DisplayName, Role, IsActive, CreatedAtUtc);
    }
}
