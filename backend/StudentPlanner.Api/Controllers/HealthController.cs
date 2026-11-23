using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos;

namespace StudentPlanner.Api.Controllers;

/// <summary>Provjera radi li API. Javni endpoint (bez prijave).</summary>
[ApiController]
[Route("api/v1/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<HealthResponse>(StatusCodes.Status200OK, "application/json")]
    public ActionResult<HealthResponse> Get()
    {
        return Ok(new HealthResponse("ok"));
    }
}
