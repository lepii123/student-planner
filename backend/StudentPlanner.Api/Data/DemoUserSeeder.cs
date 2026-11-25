using Microsoft.AspNetCore.Identity;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data;

/// <summary>
/// Demo računi za sve tri uloge (PLAN Faza 2.2, D23). Stvaraju se samo ako ne postoje, pa je
/// ponovno pokretanje bezopasno; postojeće korisnike (i promijenjene lozinke) ne dira.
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

        foreach (var (email, displayName, role) in Users)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing is not null)
            {
                // Ako je prethodno pokretanje stalo između stvaranja i dodjele uloge, dovrši ga.
                if ((await userManager.GetRolesAsync(existing)).Count == 0)
                {
                    EnsureSucceeded(await userManager.AddToRoleAsync(existing, role), email);
                }
                continue;
            }

            var user = new AppUser
            {
                UserName = email,
                Email = email,
                DisplayName = displayName,
                CreatedAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            };

            EnsureSucceeded(await userManager.CreateAsync(user, password), email);
            EnsureSucceeded(await userManager.AddToRoleAsync(user, role), email);
        }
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
