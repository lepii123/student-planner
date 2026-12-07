using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Schedule;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Raspored kolegija prijavljenog korisnika (PLAN 9.2, 7.5).</summary>
/// <remarks>
/// Svi endpointi traže prijavu (401). Tuđi ili nepostojeći kolegij i termin drugog kolegija → 404.
/// POST/PUT/DELETE dokumentiraju i 400 jer ga vraća provjera X-Requested-With (9.1).
/// </remarks>
[Route("api/v1/courses/{courseId:int}/schedule")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
public sealed class CourseScheduleController(ScheduleService scheduleService) : ApiControllerBase
{
    /// <summary>Termini kolegija od ponedjeljka do nedjelje, unutar dana po početku.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ScheduleSlotResponse>>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<IReadOnlyList<ScheduleSlotResponse>>> GetAll(int courseId)
    {
        var result = await scheduleService.GetAllAsync(UserId, courseId);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpGet("{slotId:int}")]
    [ProducesResponseType<ScheduleSlotResponse>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<ScheduleSlotResponse>> GetById(int courseId, int slotId)
    {
        var result = await scheduleService.GetAsync(UserId, courseId, slotId);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpPost]
    [ProducesResponseType<ScheduleSlotResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<ScheduleSlotResponse>> Create(int courseId, SaveScheduleSlotRequest request)
    {
        var result = await scheduleService.CreateAsync(UserId, courseId, request);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetById), new { courseId, slotId = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    [HttpPut("{slotId:int}")]
    [ProducesResponseType<ScheduleSlotResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<ScheduleSlotResponse>> Update(
        int courseId, int slotId, SaveScheduleSlotRequest request)
    {
        var result = await scheduleService.UpdateAsync(UserId, courseId, slotId, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpDelete("{slotId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<IActionResult> Delete(int courseId, int slotId)
    {
        var result = await scheduleService.DeleteAsync(UserId, courseId, slotId);
        return result.Succeeded ? NoContent() : Failure(result);
    }
}
