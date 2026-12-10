using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Dashboard;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Dashboard prijavljenog korisnika (PLAN 6.2, 7.2–7.4, 9.2, D45).</summary>
[Route("api/v1/dashboard")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public sealed class DashboardController(DashboardService dashboardService) : ApiControllerBase
{
    /// <summary>
    /// Hitni zadaci (do 6 i ukupan broj), najbliža 3 ispita, napredak danas, završeno po danima
    /// tekućeg tjedna, predano na vrijeme u zadnjih 30 dana i današnji raspored.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<DashboardResponse>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<DashboardResponse>> Get() => Ok(await dashboardService.GetAsync(UserId));
}
