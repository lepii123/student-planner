using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Podzadaci zadatka prijavljenog korisnika (PLAN 9.2).</summary>
/// <remarks>
/// Svi endpointi traže prijavu (401). Tuđi ili nepostojeći zadatak i podzadatak drugog zadatka → 404.
/// POST/PUT/DELETE dokumentiraju i 400 jer ga vraća provjera X-Requested-With (9.1).
/// </remarks>
[Route("api/v1/tasks/{taskId:int}/subtasks")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
public sealed class SubtasksController(SubtaskService subtaskService) : ApiControllerBase
{
    /// <summary>Jedan podzadatak (za Location nakon POST; cijeli popis je u GET /tasks/{id}).</summary>
    [HttpGet("{subtaskId:int}")]
    [ProducesResponseType<SubtaskResponse>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<SubtaskResponse>> GetById(int taskId, int subtaskId)
    {
        var result = await subtaskService.GetAsync(UserId, taskId, subtaskId);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>Novi podzadatak na kraju popisa; zadatak s već 50 podzadataka → 409.</summary>
    [HttpPost]
    [ProducesResponseType<SubtaskResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<SubtaskResponse>> Create(int taskId, SaveSubtaskRequest request)
    {
        var result = await subtaskService.CreateAsync(UserId, taskId, request);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetById), new { taskId, subtaskId = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpPut("{subtaskId:int}")]
    [ProducesResponseType<SubtaskResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<SubtaskResponse>> Update(int taskId, int subtaskId, SaveSubtaskRequest request)
    {
        var result = await subtaskService.UpdateAsync(UserId, taskId, subtaskId, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpDelete("{subtaskId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<IActionResult> Delete(int taskId, int subtaskId)
    {
        var result = await subtaskService.DeleteAsync(UserId, taskId, subtaskId);
        return result.Succeeded ? NoContent() : Failure(result);
    }
}
