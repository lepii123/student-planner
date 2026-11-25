using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Provjera radi li API i je li baza dostupna. Javni endpoint (bez prijave).</summary>
[ApiController]
[Route("api/v1/health")]
[AllowAnonymous] // iznimka od globalnog [Authorize] (PLAN 10.3)
public sealed class HealthController(HealthService healthService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<HealthResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable, "application/problem+json")]
    public async Task<ActionResult<HealthResponse>> Get(CancellationToken cancellationToken)
    {
        if (!await healthService.IsDatabaseAvailableAsync(cancellationToken))
        {
            return Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                detail: "Database is unavailable.");
        }

        return Ok(new HealthResponse(Status: "ok", Database: "ok"));
    }
}
