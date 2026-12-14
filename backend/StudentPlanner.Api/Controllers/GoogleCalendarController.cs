using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Integrations;
using StudentPlanner.Api.Integrations.GoogleCalendar;

namespace StudentPlanner.Api.Controllers;

/// <summary>
/// Google Calendar veza (PLAN 9.2, 11.4): stanje i odspajanje (JSON, D57) te povezivanje.
/// connect i callback su navigacija preglednika
/// (ne fetch), pa ne vraćaju JSON nego preusmjeravaju: connect na Google, callback na
/// /app/settings?google=&lt;ishod&gt;, gdje poruku prikazuje frontend (D56). Neprijavljeni dobiva 401
/// (globalni [Authorize]). Callback je GET bez X-Requested-With (10.1); štiti ga jednokratni state.
/// </summary>
[Route("api/v1/integrations/google")]
public sealed class GoogleCalendarController(
    GoogleConnectionService connections,
    GoogleConnectionStatusService status) : ApiControllerBase
{
    public const string StateCookieName = "StudentPlanner.GoogleState";
    public const string SettingsPath = "/app/settings";
    private const string StateCookiePath = "/api/v1/integrations/google";

    /// <summary>Stanje veze prijavljenog korisnika; bez veze 200 s "notConnected" (D57).</summary>
    [HttpGet]
    [ProducesResponseType<GoogleConnectionResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public async Task<ActionResult<GoogleConnectionResponse>> Get(CancellationToken cancellationToken) =>
        Ok(await status.GetStatusAsync(UserId, cancellationToken));

    /// <summary>Odspaja: opoziva token kod Googlea (najbolji pokušaj) i briše vezu; bez veze isto 204 (D57).</summary>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public async Task<IActionResult> Delete(CancellationToken cancellationToken)
    {
        await status.DisconnectAsync(UserId, cancellationToken);
        return NoContent();
    }

    /// <summary>Sprema state u kratkotrajni kolačić i preusmjerava na Googleovu prijavu.</summary>
    [HttpGet("connect")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public IActionResult Connect()
    {
        if (!connections.IsConfigured)
        {
            return RedirectToSettings(GoogleConnectOutcome.Unavailable);
        }

        var start = connections.StartConnect(UserId);
        Response.Cookies.Append(StateCookieName, start.StateCookie, new CookieOptions
        {
            HttpOnly = true,
            // Lax: kolačić se šalje i kad se Google vrati običnim preusmjeravanjem (GET na vrhu).
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Path = StateCookiePath,
            Expires = start.ExpiresAt,
        });

        return Redirect(start.AuthorizationUrl.ToString());
    }

    /// <summary>Google se vraća ovamo: provjera state-a, zamjena koda, spremanje veze, povratak na Postavke.</summary>
    [HttpGet("callback")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public async Task<IActionResult> Callback(
        [FromQuery] string? code,
        [FromQuery] string? state,
        [FromQuery] string? error,
        CancellationToken cancellationToken)
    {
        // State vrijedi samo jednom: kolačić se briše odmah, bez obzira na ishod (ako ga ima).
        var stateCookie = Request.Cookies[StateCookieName];
        if (stateCookie is not null)
        {
            Response.Cookies.Delete(StateCookieName, new CookieOptions { Path = StateCookiePath });
        }

        if (!connections.IsConfigured)
        {
            return RedirectToSettings(GoogleConnectOutcome.Unavailable);
        }

        var outcome = await connections.CompleteConnectAsync(
            UserId, new GoogleCallback(code, state, error, stateCookie), cancellationToken);
        return RedirectToSettings(outcome);
    }

    private RedirectResult RedirectToSettings(GoogleConnectOutcome outcome) =>
        Redirect($"{SettingsPath}?google={outcome.ToString().ToLowerInvariant()}");
}
