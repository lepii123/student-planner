using Microsoft.AspNetCore.Identity;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Middleware;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Configuration;

/// <summary>Identity, kolačić za prijavu i provjera valjanosti kolačića (PLAN 10.1, 10.2).</summary>
public static class IdentitySetup
{
    public static IServiceCollection AddAppIdentity(this IServiceCollection services)
    {
        services
            .AddIdentity<AppUser, IdentityRole>(options =>
            {
                // Lozinka: najmanje 8 znakova, barem jedan broj i jedno slovo (slovo: LetterPasswordValidator).
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;

                // Lockout: 5 krivih lozinki zaredom = račun zaključan 5 minuta.
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddPasswordValidator<LetterPasswordValidator>();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "StudentPlanner.Auth";
            options.Cookie.HttpOnly = true;                                 // JavaScript ga ne može pročitati
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Secure na https-u (D22)
            // API vraća 401/403 umjesto preusmjeravanja na stranicu za prijavu.
            options.Events.OnRedirectToLogin = ApiCookieEvents.RespondUnauthorized;
            options.Events.OnRedirectToAccessDenied = ApiCookieEvents.RespondForbidden;
        });

        // Kolačić se svake minute uspoređuje s korisnikom u bazi (security stamp). Kad se stamp
        // promijeni (deaktivacija, promjena uloge — UpdateSecurityStampAsync), stari kolačić
        // najkasnije za minutu prestaje vrijediti i korisnik je odjavljen (PLAN 10.2); nakon
        // ponovne prijave kolačić ima novu ulogu.
        services.Configure<SecurityStampValidatorOptions>(options =>
            options.ValidationInterval = TimeSpan.FromMinutes(1));

        return services;
    }
}
