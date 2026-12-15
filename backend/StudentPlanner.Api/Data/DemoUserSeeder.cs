using Microsoft.AspNetCore.Identity;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data;

/// <summary>
/// Demo računi za sve tri uloge (PLAN Faza 2.2, D23) i nekoliko izmišljenih studenata za popis
/// korisnika u adminu (D40). Stvaraju se samo ako ne postoje, pa je ponovno pokretanje bezopasno;
/// postojeće korisnike (i promijenjene lozinke, ulogu, aktivnost) ne dira.
/// </summary>
public static class DemoUserSeeder
{
    public static readonly IReadOnlyList<(string Email, string DisplayName, string Role)> Users =
    [
        ("admin@studentplanner.hr", "Demo Admin", Roles.Admin),
        ("urednik@studentplanner.hr", "Demo Urednik", Roles.Editor),
        ("student@studentplanner.hr", "Demo Student", Roles.Student),
    ];

    /// <summary>
    /// Izmišljeni studenti samo za admin ekran: <b>bez lozinke</b>, pa se ne mogu prijaviti; jedan je
    /// deaktiviran. Registrirani su prije zadanog broja dana, da stupac „Registriran“ nije svugdje isti.
    /// </summary>
    public static readonly IReadOnlyList<(string Email, string DisplayName, bool IsActive, int RegisteredDaysAgo)> ListedStudents =
    [
        ("ana.horvat@studentplanner.hr", "Ana Horvat", true, 62),
        ("marko.kovacevic@studentplanner.hr", "Marko Kovačević", true, 58),
        ("ivana.babic@studentplanner.hr", "Ivana Babić", true, 41),
        ("luka.maric@studentplanner.hr", "Luka Marić", true, 27),
        ("petra.juric@studentplanner.hr", "Petra Jurić", true, 9),
        ("ivan.novak@studentplanner.hr", "Ivan Novak", false, 75),
    ];

    /// <summary>
    /// Poziva se pri pokretanju. Ne ruši aplikaciju: ako je seeder isključen, lozinka nije postavljena
    /// ili baza nije dostupna, samo zapiše upozorenje u log (D23 — pokretanje ne ovisi o bazi).
    /// </summary>
    public static async Task TrySeedAsync(IServiceProvider services)
    {
        var options = services.GetRequiredService<IConfiguration>()
            .GetSection(DemoUserOptions.SectionName).Get<DemoUserOptions>() ?? new DemoUserOptions();
        if (!options.Enabled)
        {
            return;
        }

        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DemoUserSeeder));
        if (string.IsNullOrWhiteSpace(options.Password))
        {
            logger.LogWarning("Demo korisnici nisu stvoreni: nedostaje DemoUsers:Password u user-secrets.");
            return;
        }

        try
        {
            await SeedAsync(services, options.Password);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Demo korisnici nisu stvoreni (baza nedostupna ili neispravna lozinka).");
        }
    }

    public static async Task SeedAsync(IServiceProvider services, string password)
    {
        using var scope = services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
        foreach (var (email, displayName, role) in Users)
        {
            await EnsureUserAsync(userManager, email, role, password, () => new AppUser
            {
                DisplayName = displayName,
                CreatedAtUtc = nowUtc,
            });
        }
        foreach (var (email, displayName, isActive, registeredDaysAgo) in ListedStudents)
        {
            await EnsureUserAsync(userManager, email, Roles.Student, password: null, () => new AppUser
            {
                DisplayName = displayName,
                IsActive = isActive,
                CreatedAtUtc = nowUtc.AddDays(-registeredDaysAgo),
            });
        }
    }

    /// <summary>
    /// Stvara korisnika s ulogom ako ne postoji; postojećeg ne mijenja, osim što mu dodijeli ulogu ako
    /// je prethodno pokretanje stalo između stvaranja i dodjele uloge. Bez lozinke (null) se ne može prijaviti.
    /// </summary>
    private static async Task EnsureUserAsync(
        UserManager<AppUser> userManager, string email, string role, string? password, Func<AppUser> newUser)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            if ((await userManager.GetRolesAsync(existing)).Count == 0)
            {
                EnsureSucceeded(await userManager.AddToRoleAsync(existing, role), email);
            }
            return;
        }

        var user = newUser();
        user.UserName = email;
        user.Email = email;
        var created = password is null
            ? await userManager.CreateAsync(user)
            : await userManager.CreateAsync(user, password);
        EnsureSucceeded(created, email);
        EnsureSucceeded(await userManager.AddToRoleAsync(user, role), email);
    }

    private static void EnsureSucceeded(IdentityResult result, string email)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Demo user {email}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
        }
    }
}
