using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Semesters;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Semestri prijavljenog korisnika (PLAN 9.2, pravila 7.6, D29, D32).</summary>
/// <remarks>
/// Svi endpointi traže prijavu (401). POST/PUT/DELETE dokumentiraju i 400 jer ga vraća provjera
/// X-Requested-With (9.1). Tuđi semestar → 404.
/// </remarks>
[Route("api/v1/semesters")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public sealed class SemestersController(SemesterService semesterService) : ApiControllerBase
{
    /// <summary>Svi semestri, najnoviji prvi; status (upcoming/current/ended) izračunat iz datuma.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SemesterResponse>>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<IReadOnlyList<SemesterResponse>>> GetAll() =>
        Ok(await semesterService.GetAllAsync(UserId));

    /// <summary>Trenutni semestar: tekući, inače najbliži nadolazeći, inače zadnji završeni (D32).</summary>
    [HttpGet("current")]
    [ProducesResponseType<SemesterResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<SemesterResponse>> GetCurrent()
    {
        var result = await semesterService.GetCurrentAsync(UserId);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<SemesterResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<SemesterResponse>> GetById(int id)
    {
        var result = await semesterService.GetAsync(UserId, id);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpPost]
    [ProducesResponseType<SemesterResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<SemesterResponse>> Create(SaveSemesterRequest request)
    {
        var result = await semesterService.CreateAsync(UserId, request);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<SemesterResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<SemesterResponse>> Update(int id, SaveSemesterRequest request)
    {
        var result = await semesterService.UpdateAsync(UserId, id, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await semesterService.DeleteAsync(UserId, id);
        return result.Succeeded ? NoContent() : Failure(result);
    }
}
