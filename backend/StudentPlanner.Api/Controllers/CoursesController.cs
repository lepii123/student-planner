using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Courses;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Kolegiji prijavljenog korisnika i njihova konačna ocjena (PLAN 9.2, 7.7).</summary>
/// <remarks>
/// Svi endpointi traže prijavu (401). POST/PUT/DELETE dokumentiraju i 400 jer ga vraća provjera
/// X-Requested-With (9.1). Tuđi kolegij → 404; tuđi semestar u tijelu zahtjeva → 400 uz SemesterId.
/// </remarks>
[Route("api/v1/courses")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public sealed class CoursesController(CourseService courseService) : ApiControllerBase
{
    /// <summary>Kolegiji po nazivu; uz ?semesterId= samo kolegiji tog semestra.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CourseResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<IReadOnlyList<CourseResponse>>> GetAll([FromQuery] int? semesterId) =>
        Ok(await courseService.GetAllAsync(UserId, semesterId));

    [HttpGet("{id:int}")]
    [ProducesResponseType<CourseResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<CourseResponse>> GetById(int id)
    {
        var result = await courseService.GetAsync(UserId, id);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpPost]
    [ProducesResponseType<CourseResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<CourseResponse>> Create(SaveCourseRequest request)
    {
        var result = await courseService.CreateAsync(UserId, request);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<CourseResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<CourseResponse>> Update(int id, SaveCourseRequest request)
    {
        var result = await courseService.UpdateAsync(UserId, id, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>Konačna ocjena 1–5, ili null = nije ocijenjeno (D47). Izvan 1–5 → 400 uz FinalGrade.</summary>
    [HttpPut("{id:int}/grade")]
    [ProducesResponseType<CourseResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<CourseResponse>> SetGrade(int id, SaveGradeRequest request)
    {
        var result = await courseService.SetGradeAsync(UserId, id, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await courseService.DeleteAsync(UserId, id);
        return result.Succeeded ? NoContent() : Failure(result);
    }
}
