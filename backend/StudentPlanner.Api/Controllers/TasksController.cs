using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Zadaci prijavljenog korisnika (PLAN 9.2, pravila 7.1, 7.2). Podzadaci: SubtasksController.</summary>
/// <remarks>
/// Svi endpointi traže prijavu (401). Tuđi zadatak → 404; tuđi ili nepostojeći kolegij u tijelu → 400
/// uz CourseId. POST/PUT/PATCH/DELETE dokumentiraju i 400 jer ga vraća provjera X-Requested-With (9.1).
/// </remarks>
[Route("api/v1/tasks")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public sealed class TasksController(TaskService taskService) : ApiControllerBase
{
    /// <summary>
    /// Stranica zadataka s filtrima (status/priority/type primaju više vrijednosti), pretragom po
    /// naslovu i opisu i poretkom po roku, prioritetu i vremenu stvaranja. Neispravan upit → 400.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<PagedResponse<TaskListItemResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<PagedResponse<TaskListItemResponse>>> GetAll([FromQuery] TaskFilter filter) =>
        Ok(await taskService.GetPageAsync(UserId, filter));

    [HttpGet("{id:int}")]
    [ProducesResponseType<TaskResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<TaskResponse>> GetById(int id)
    {
        var result = await taskService.GetAsync(UserId, id);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>
    /// Novi zadatak (status je uvijek "todo"); može odmah sadržavati do 50 podzadataka. Tijelo se
    /// najprije provjerava JSON Schemom (GET /api/v1/schemas/create-task, PLAN 9.3).
    /// </summary>
    [HttpPost]
    [ValidateJsonSchema(JsonSchemaValidator.CreateTask)]
    [ProducesResponseType<TaskResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<TaskResponse>> Create(CreateTaskRequest request)
    {
        var result = await taskService.CreateAsync(UserId, request);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    /// <summary>Puna izmjena polja zadatka; status se mijenja samo kroz PATCH …/status (D14).</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<TaskResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<TaskResponse>> Update(int id, SaveTaskRequest request)
    {
        var result = await taskService.UpdateAsync(UserId, id, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>Promjena statusa; server postavlja ili briše CompletedAtUtc (D15).</summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<TaskResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<TaskResponse>> ChangeStatus(int id, ChangeTaskStatusRequest request)
    {
        var result = await taskService.ChangeStatusAsync(UserId, id, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await taskService.DeleteAsync(UserId, id);
        return result.Succeeded ? NoContent() : Failure(result);
    }
}
