using Google;
using Google.Apis.Auth.OAuth2.Responses;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.GoogleCalendar;
using StudentPlanner.Api.Integrations.GoogleCalendar;

namespace StudentPlanner.Api.Controllers;

/// <summary>
/// Proof of concept povezivanja s Google Calendarom (PLAN Faza 2.5). Obje akcije traže prijavu
/// (globalni [Authorize]). Adrese su već konačne (PLAN 9.2), pa postavke u Google Consoleu
/// ostaju iste; u Fazi 6 ovaj kontroler zamjenjuje pravi (spremanje veze, status, odspajanje).
/// Isprobavanje: prijavljen otvori http://localhost:5173/api/v1/integrations/google/connect.
/// </summary>
[ApiController]
[Route("api/v1/integrations/google")]
public sealed class GoogleCalendarPocController(
    GoogleCalendarPocService googleService,
    ILogger<GoogleCalendarPocController> logger) : ControllerBase
{
    public const string StateCookieName = "StudentPlanner.GoogleState";
    private const string StateCookiePath = "/api/v1/integrations/google";

    /// <summary>Sprema OAuth state u kratkotrajni kolačić i preusmjerava na Googleovu prijavu.</summary>
    [HttpGet("connect")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable, "application/problem+json")]
    public IActionResult Connect()
    {
        if (!googleService.IsConfigured)
        {
            return NotConfigured();
        }

        var state = GoogleOAuthState.Create();
        Response.Cookies.Append(StateCookieName, state, new CookieOptions
        {
            HttpOnly = true,
            // Lax: kolačić se šalje i kad se Google vrati običnim preusmjeravanjem (GET na vrhu).
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Path = StateCookiePath,
            MaxAge = TimeSpan.FromMinutes(10),
        });

        return Redirect(googleService.BuildAuthorizationUrl(state).ToString());
    }

    /// <summary>Google se vraća ovamo: provjera state, zamjena koda za token, 5 nadolazećih događaja.</summary>
    [HttpGet("callback")]
    [ProducesResponseType<IReadOnlyList<GoogleEventResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable, "application/problem+json")]
    public async Task<ActionResult<IReadOnlyList<GoogleEventResponse>>> Callback(
        [FromQuery] string? code,
        [FromQuery] string? state,
        [FromQuery] string? error,
        CancellationToken cancellationToken)
    {
        if (!googleService.IsConfigured)
        {
            return NotConfigured();
        }

        // State vrijedi samo jednom: kolačić se briše odmah, bez obzira na ishod.
        var expectedState = Request.Cookies[StateCookieName];
        Response.Cookies.Delete(StateCookieName, new CookieOptions { Path = StateCookiePath });

        if (!GoogleOAuthState.Matches(expectedState, state))
        {
            // Sigurnosni događaj; zapisuje se samo je li što stiglo, nikad same vrijednosti.
            logger.LogWarning(
                "OAuth state ne odgovara: kolačić stigao = {HasCookie}, state u adresi stigao = {HasState}.",
                !string.IsNullOrEmpty(expectedState), !string.IsNullOrEmpty(state));
            return Problem(statusCode: StatusCodes.Status400BadRequest, detail: "Invalid or missing OAuth state.");
        }
        if (error is not null || string.IsNullOrEmpty(code))
        {
            // Npr. error=access_denied kad korisnik odbije dozvolu.
            return Problem(statusCode: StatusCodes.Status400BadRequest, detail: "Google authorization was not granted.");
        }

        try
        {
            return Ok(await googleService.GetUpcomingEventsAsync(code, cancellationToken));
        }
        catch (TokenResponseException ex)
        {
            logger.LogWarning(ex, "Google odbio zamjenu koda za token.");
            return Problem(statusCode: StatusCodes.Status400BadRequest, detail: "Authorization code is invalid or expired.");
        }
        catch (Exception ex) when (
            ex is GoogleApiException or HttpRequestException
            // Istek veze prema Googleu (ne prekid od strane našeg klijenta) — također "Google nedostupan".
            || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning(ex, "Google Calendar nije odgovorio ispravno.");
            return Problem(statusCode: StatusCodes.Status502BadGateway, detail: "Google Calendar is unavailable.");
        }
    }

    private ObjectResult NotConfigured() =>
        Problem(statusCode: StatusCodes.Status503ServiceUnavailable, detail: "Google integration is not configured.");
}
