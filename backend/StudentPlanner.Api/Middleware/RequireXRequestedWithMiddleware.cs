using Microsoft.AspNetCore.Mvc;

namespace StudentPlanner.Api.Middleware;

/// <summary>
/// Zaštita od CSRF-a (PLAN 10.1): zahtjevi koji mijenjaju podatke (POST/PUT/PATCH/DELETE)
/// moraju imati header "X-Requested-With: XMLHttpRequest". Tuđa web stranica ga ne može dodati
/// zahtjevu prema nama bez CORS dozvole (koju ne dajemo), a obična HTML forma ga ne šalje.
/// Bez headera: 400 ProblemDetails. Vrijedi za sve putanje (aplikacija nema drugih endpointa
/// koji mijenjaju podatke), pa nema dvojbe oko pisanja putanje (/api, /API, //api…).
/// GET zahtjevi ne smiju mijenjati podatke — samo zato ih ova zaštita smije preskočiti.
/// Jedina svjesna iznimka je Google OAuth callback (GET /api/v1/integrations/google/callback):
/// povratak s Googlea je obično preusmjeravanje preglednika i ne može nositi ovaj header, pa ga
/// umjesto toga štiti jednokratni OAuth state (Integrations/GoogleCalendar/GoogleOAuthState.cs).
/// </summary>
public sealed class RequireXRequestedWithMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Requested-With";
    public const string ExpectedValue = "XMLHttpRequest";

    public async Task InvokeAsync(HttpContext context, IProblemDetailsService problemDetailsService)
    {
        if (ChangesData(context.Request.Method)
            && context.Request.Headers[HeaderName] != ExpectedValue)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                ProblemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Detail = $"Missing header {HeaderName}: {ExpectedValue}.",
                },
            });
            return;
        }

        await next(context);
    }

    private static bool ChangesData(string method) =>
        HttpMethods.IsPost(method) || HttpMethods.IsPut(method)
        || HttpMethods.IsPatch(method) || HttpMethods.IsDelete(method);
}
