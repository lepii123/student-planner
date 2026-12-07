using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>
/// JSON Sheme kojima API provjerava tijela zahtjeva (PLAN 9.2 "Sistem", 9.3) — za demonstraciju
/// i za klijente koji žele provjeriti zahtjev prije slanja. Traži prijavu kao i ostatak API-ja (D38).
/// </summary>
[Route("api/v1/schemas")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public sealed class SchemasController(JsonSchemaValidator validator) : ApiControllerBase
{
    /// <summary>Shema tijela POST /api/v1/tasks.</summary>
    [HttpGet("create-task")]
    [ProducesResponseType<JsonElement>(StatusCodes.Status200OK, "application/json")]
    public ActionResult<JsonElement> GetCreateTask() =>
        Ok(validator.GetDocument(JsonSchemaValidator.CreateTask));
}
