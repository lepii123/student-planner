using Microsoft.AspNetCore.StaticFiles;

namespace StudentPlanner.Api.Configuration;

/// <summary>
/// Izgrađeni React (frontend/npm run build:wwwroot) iz wwwroot na istoj adresi kao API (D62).
/// Uključuje se samo ako postoji wwwroot/index.html: u razvoju React poslužuje Vite (5173),
/// pa se API ponaša isto kao bez ovog koda.
/// </summary>
public static class SpaHosting
{
    private const string IndexFile = "index.html";
    private const string ConstraintName = "spaRoute";

    /// <summary>Registrira ograničenje rute "spaRoute" (SpaRouteConstraint).</summary>
    public static IServiceCollection AddSpaHosting(this IServiceCollection services) =>
        services.Configure<RouteOptions>(options =>
            options.SetParameterPolicy<SpaRouteConstraint>(ConstraintName));

    /// <summary>
    /// Javne datoteke Reacta (JS, CSS, slike početne stranice). Mora biti prije UseAuthorization,
    /// inače bi globalni [Authorize] neprijavljenom vratio 401 i za skripte početne stranice.
    /// </summary>
    public static WebApplication UseSpaStaticFiles(this WebApplication app)
    {
        if (HasBuild(app))
        {
            app.UseStaticFiles(new StaticFileOptions { OnPrepareResponse = SetCacheHeaders });
        }
        return app;
    }

    /// <summary>
    /// Svaka React ruta (/, /login, /app/tasks/5 …) vraća index.html, pa osvježavanje stranice radi.
    /// "nonfile" propušta putanje s točkom (assets/x.js) do statičkih datoteka; "spaRoute" izuzima
    /// /api i /uploads. Javno (AllowAnonymous), jer React sam šalje neprijavljene na prijavu.
    /// </summary>
    public static WebApplication MapSpaFallback(this WebApplication app)
    {
        if (HasBuild(app))
        {
            app.MapFallbackToFile(
                    $"{{*path:nonfile:{ConstraintName}}}",
                    IndexFile,
                    new StaticFileOptions { OnPrepareResponse = SetCacheHeaders })
                .AllowAnonymous();
        }
        return app;
    }

    private static bool HasBuild(WebApplication app) =>
        app.Environment.WebRootFileProvider.GetFileInfo(IndexFile).Exists;

    private static void SetCacheHeaders(StaticFileResponseContext context)
    {
        var headers = context.Context.Response.Headers;
        if (context.File.Name == IndexFile)
        {
            // index.html se uvijek provjerava, pa preglednik nakon novog builda dobije nove skripte.
            headers.CacheControl = "no-cache";
        }
        else if (context.Context.Request.Path.StartsWithSegments("/assets"))
        {
            // Vite u ime datoteke stavlja hash sadržaja: ista adresa = isti sadržaj zauvijek.
            headers.CacheControl = "public, max-age=31536000, immutable";
        }
        headers.XContentTypeOptions = "nosniff";
    }
}
