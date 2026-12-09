using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Events;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Vlastiti događaji prijavljenog korisnika (PLAN 8.1, 9.2, D42). Popis ide kroz GET /calendar.</summary>
/// <remarks>
/// Svi endpointi traže prijavu (401). Tuđi događaj → 404; tuđi ili nepostojeći kolegij u tijelu → 400
/// uz CourseId. POST/PUT/DELETE dokumentiraju i 400 jer ga vraća provjera X-Requested-With (9.1).
/// </remarks>
[Route("api/v1/events")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public sealed class EventsController(EventService eventService) : ApiControllerBase
{
    [HttpGet("{id:int}")]
    [ProducesResponseType<EventResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<EventResponse>> GetById(int id)
    {
        var result = await eventService.GetAsync(UserId, id);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>
    /// Novi događaj. Vremena moraju imati oznaku zone ("…Z" ili "…+01:00"); spremaju se u UTC-u na
    /// minutu. Kraj poslije početka, najviše 14 dana trajanja (400 uz EndAtUtc).
    /// </summary>
    [HttpPost]
    [ProducesResponseType<EventResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<EventResponse>> Create(SaveEventRequest request)
    {
        var result = await eventService.CreateAsync(UserId, request);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    /// <summary>Puna izmjena događaja (D14); ista pravila kao kod stvaranja.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<EventResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<EventResponse>> Update(int id, SaveEventRequest request)
    {
        var result = await eventService.UpdateAsync(UserId, id, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await eventService.DeleteAsync(UserId, id);
        return result.Succeeded ? NoContent() : Failure(result);
    }
}
