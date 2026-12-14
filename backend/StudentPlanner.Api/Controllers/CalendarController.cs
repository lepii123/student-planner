using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Kalendar prijavljenog korisnika: svi izvori u jednom obliku (PLAN 9.2, 7.5, D43).</summary>
[Route("api/v1/calendar")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public sealed class CalendarController(CalendarService calendarService) : ApiControllerBase
{
    /// <summary>
    /// Stavke za lokalne datume [from, to) u zoni korisnika, najviše 62 dana: vlastiti događaji,
    /// rokovi (bez otkazanih), predavanja i Google događaji (sources.google kaže stanje Googlea,
    /// D58). Neispravan raspon → 400 uz From ili To.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<CalendarResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<CalendarResponse>> Get(
        [FromQuery] CalendarQuery query, CancellationToken cancellationToken)
    {
        var result = await calendarService.GetAsync(UserId, query, cancellationToken);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }
}
