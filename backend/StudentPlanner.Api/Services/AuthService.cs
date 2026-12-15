using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Auth;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Registracija, prijava, odjava, trenutni korisnik, profil i promjena lozinke. Lozinke hashira Identity (UserManager),
/// a kolačić postavlja/briše SignInManager.
/// </summary>
public sealed class AuthService(
    AppDbContext db,
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    TimeProvider timeProvider)
{
    /// <summary>Novi korisnik dobiva ulogu Student. Ne prijavljuje ga automatski.</summary>
    public async Task<RegisterResult> RegisterAsync(RegisterRequest request)
    {
        if (await userManager.FindByEmailAsync(request.Email) is not null)
        {
            return new RegisterResult(RegisterStatus.EmailTaken);
        }

        var user = new AppUser
        {
            UserName = request.Email, // prijava je e-mailom, pa je korisničko ime isto što i e-mail
            Email = request.Email,
            DisplayName = request.DisplayName.Trim(),
            CreatedAtUtc = timeProvider.GetUtcNow().UtcDateTime,
        };

        // Korisnik i uloga upisuju se zajedno ili nikako: ako dodavanje uloge padne, transakcija se
        // poništi (await using → Dispose bez Commit) i ne ostaje korisnik bez uloge.
        // UserManager koristi isti (scoped) AppDbContext, pa je unutar ove transakcije.
        await using var transaction = await db.Database.BeginTransactionAsync();

        IdentityResult created;
        try
        {
            created = await userManager.CreateAsync(user, request.Password);
        }
        catch (DbUpdateException ex) when (MySqlErrors.IsDuplicateKey(ex))
        {
            // Dva istovremena zahtjeva s istim e-mailom: oba prođu provjeru gore, a drugi INSERT
            // odbije jedinstveni indeks na korisničkom imenu (= e-mail) u bazi.
            return new RegisterResult(RegisterStatus.EmailTaken);
        }

        if (!created.Succeeded)
        {
            // Pravila lozinke ili e-maila, razvrstana po polju na koje se odnose.
            return created.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName")
                ? new RegisterResult(RegisterStatus.EmailTaken)
                : new RegisterResult(RegisterStatus.ValidationFailed, Errors: GroupByField(created.Errors));
        }

        var roleAdded = await userManager.AddToRoleAsync(user, Roles.Student);
        if (!roleAdded.Succeeded)
        {
            // Korisnik bez uloge krši pravilo "točno jedna uloga" (PLAN 10.2) — to je greška sustava (500).
            throw new InvalidOperationException(
                $"Adding role {Roles.Student} failed: {string.Join("; ", roleAdded.Errors.Select(e => e.Code))}");
        }

        await transaction.CommitAsync();
        return new RegisterResult(RegisterStatus.Success, ToMeResponse(user, Roles.Student));
    }

    /// <summary>
    /// Prijava: postavlja kolačić i vraća korisnika. Nepostojeći e-mail, kriva lozinka i deaktiviran
    /// račun daju isti ishod (InvalidCredentials). Zaključan račun (5 krivih lozinki) daje LockedOut,
    /// da korisnik zna zašto ne može ući — to otkriva da račun postoji, ali to ionako otkriva i
    /// registracija (409). Vrijeme odgovora se također razlikuje (za nepostojeći račun lozinka se
    /// ne provjerava), pa se postojanje računa ne skriva dodatno.
    /// </summary>
    public async Task<LoginResult> LoginAsync(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || !user.IsActive)
        {
            return new LoginResult(LoginStatus.InvalidCredentials);
        }

        // isPersistent: kolačić preživi zatvaranje preglednika (14 dana, produljuje se uz korištenje).
        // lockoutOnFailure: svaka kriva lozinka se broji; peta zaredom zaključava račun na 5 minuta.
        var result = await signInManager.PasswordSignInAsync(
            user, request.Password, isPersistent: true, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            // Napomena: Identity kraj zaključavanja računa svojim satom (sistemsko vrijeme), a ne
            // našim TimeProviderom; u radu su to isti sat. Kad bi testovi podmetnuli lažni
            // TimeProvider, Retry-After bi odstupao.
            var lockoutEnd = await userManager.GetLockoutEndDateAsync(user);
            var remaining = lockoutEnd - timeProvider.GetUtcNow();
            return new LoginResult(LoginStatus.LockedOut, RetryAfter: remaining);
        }

        return result.Succeeded
            ? new LoginResult(LoginStatus.Success, ToMeResponse(user, await GetRoleAsync(user)))
            : new LoginResult(LoginStatus.InvalidCredentials);
    }

    public Task LogoutAsync() => signInManager.SignOutAsync();

    /// <summary>
    /// Mijenja ime i vremensku zonu prijavljenog korisnika (UserId iz claimsa, D61). Zona je već
    /// provjerena (TimeZoneRules).
    /// </summary>
    public async Task<ProfileUpdateResult> UpdateProfileAsync(ClaimsPrincipal principal, UpdateProfileRequest request)
    {
        var user = await userManager.GetUserAsync(principal);
        if (user is null)
        {
            return new ProfileUpdateResult(ProfileUpdateStatus.UserNotFound);
        }

        user.DisplayName = request.DisplayName.Trim();
        user.TimeZoneId = request.TimeZoneId;

        // UpdateAsync ne mijenja security stamp, pa korisnik ostaje prijavljen.
        var result = await userManager.UpdateAsync(user);
        // Dva istovremena spremanja (npr. dvije kartice): drugo ima zastarjeli ConcurrencyStamp.
        if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.ConcurrencyFailure)))
        {
            return new ProfileUpdateResult(ProfileUpdateStatus.Conflict);
        }
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Profile update failed: " + string.Join("; ", result.Errors.Select(e => e.Code)));
        }

        return new ProfileUpdateResult(ProfileUpdateStatus.Updated, ToMeResponse(user, await GetRoleAsync(user)));
    }

    /// <summary>
    /// Promjena lozinke prijavljenog korisnika (D65). Identity provjerava trenutnu lozinku i pravila
    /// nove, a ChangePasswordAsync mijenja i security stamp, pa ostale sesije (drugi preglednici)
    /// prestaju vrijediti najkasnije za minutu (PLAN 10.2). Trenutna sesija se odmah odjavljuje:
    /// korisnik se ponovno prijavljuje novom lozinkom.
    /// </summary>
    /// <summary>Greška uz NewPassword kad je nova lozinka ista kao trenutna; frontend je prepoznaje po tekstu.</summary>
    public const string SamePasswordMessage = "New password must be different from the current password.";

    public async Task<PasswordChangeResult> ChangePasswordAsync(
        ClaimsPrincipal principal, ChangePasswordRequest request)
    {
        var user = await userManager.GetUserAsync(principal);
        if (user is null)
        {
            return new PasswordChangeResult(PasswordChangeStatus.UserNotFound);
        }
        if (request.NewPassword == request.CurrentPassword)
        {
            return Invalid(nameof(ChangePasswordRequest.NewPassword), SamePasswordMessage);
        }

        var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.ConcurrencyFailure)))
        {
            return new PasswordChangeResult(PasswordChangeStatus.Conflict);
        }
        if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch)))
        {
            // Ne broji se u zaključavanje računa (D65): korisnik je već prijavljen, a pogađanje
            // trenutne lozinke ograničava rate limit po IP adresi, kao kod prijave.
            return Invalid(nameof(ChangePasswordRequest.CurrentPassword), "Current password is incorrect.");
        }
        if (!result.Succeeded)
        {
            // Ostale greške su pravila nove lozinke (PasswordTooShort, PasswordRequiresDigit…).
            return new PasswordChangeResult(PasswordChangeStatus.ValidationFailed,
                new Dictionary<string, string[]>
                {
                    [nameof(ChangePasswordRequest.NewPassword)] = result.Errors.Select(e => e.Description).ToArray(),
                });
        }

        await signInManager.SignOutAsync();
        return new PasswordChangeResult(PasswordChangeStatus.Changed);
    }

    /// <summary>Korisnik iz kolačića (UserId iz claimsa), ili null ako u međuvremenu više ne postoji.</summary>
    public async Task<MeResponse?> GetCurrentUserAsync(ClaimsPrincipal principal)
    {
        var user = await userManager.GetUserAsync(principal);
        return user is null ? null : ToMeResponse(user, await GetRoleAsync(user));
    }

    // Svaki korisnik ima točno jednu ulogu (PLAN 10.2); korisnik bez uloge je greška u podacima.
    private async Task<string> GetRoleAsync(AppUser user) =>
        (await userManager.GetRolesAsync(user)).SingleOrDefault()
        ?? throw new InvalidOperationException($"User {user.Id} has no role.");

    // Identityjeve greške lozinke imaju kod "Password…" (npr. PasswordTooShort) ili naš
    // PasswordRequiresLetter; ostale (InvalidEmail, InvalidUserName…) odnose se na e-mail.
    private static Dictionary<string, string[]> GroupByField(IEnumerable<IdentityError> errors) =>
        errors
            .GroupBy(e => e.Code.StartsWith("Password", StringComparison.Ordinal)
                ? nameof(RegisterRequest.Password)
                : nameof(RegisterRequest.Email))
            .ToDictionary(group => group.Key, group => group.Select(e => e.Description).ToArray());

    private static PasswordChangeResult Invalid(string field, string message) =>
        new(PasswordChangeStatus.ValidationFailed, new Dictionary<string, string[]> { [field] = [message] });

    private static MeResponse ToMeResponse(AppUser user, string role) =>
        new(user.Id, user.Email!, user.DisplayName, role, user.TimeZoneId);
}
