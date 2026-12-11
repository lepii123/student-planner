using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Grades;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Pregled ocjena prijavljenog korisnika (PLAN 7.7, 9.2, D47).</summary>
[Route("api/v1/grades")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public sealed class GradesController(GradeService gradeService) : ApiControllerBase
{
    /// <summary>
    /// Prosjek, ECTS ostvaren / upisan i kolegiji; uz ?semesterId= za taj semestar, bez njega
    /// ukupno. Tuđi ili nepostojeći semestar → 404.
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType<GradeSummaryResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<GradeSummaryResponse>> GetSummary([FromQuery] int? semesterId)
    {
        var result = await gradeService.GetSummaryAsync(UserId, semesterId);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }
}
