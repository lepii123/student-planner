using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace StudentPlanner.Api.Middleware;

/// <summary>
/// Identityjev kolačić po zadanom neprijavljene preusmjerava (302) na /Account/Login, a one bez
/// uloge na /Account/AccessDenied. Za API to ne valja: React bi dobio HTML umjesto greške.
/// Ovdje te događaje pretvaramo u 401/403 s ProblemDetails tijelom (PLAN 10.1).
/// </summary>
public static class ApiCookieEvents
{
    public static Task RespondUnauthorized(RedirectContext<CookieAuthenticationOptions> context) =>
        WriteProblemAsync(context.HttpContext, StatusCodes.Status401Unauthorized);

    public static Task RespondForbidden(RedirectContext<CookieAuthenticationOptions> context) =>
        WriteProblemAsync(context.HttpContext, StatusCodes.Status403Forbidden);

    private static async Task WriteProblemAsync(HttpContext httpContext, int statusCode)
    {
        httpContext.Response.StatusCode = statusCode;

        // TryWriteAsync: ako klijent ne prihvaća JSON (npr. samo Accept: text/html), ostaje samo
        // statusni kod umjesto iznimke (koja bi 401 pretvorila u 500).
        var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails { Status = statusCode }, // title/type dopunjuje okvir (D19)
        });
    }
}
