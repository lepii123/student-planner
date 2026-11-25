using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Endpoint samo za Admina, koji postoji SAMO u testovima (ApiFactoryBase ga dodaje kao
/// ApplicationPart). Pravi admin endpointi dolaze u Fazi 5; do tada ovim dokazujemo da
/// [Authorize(Roles = …)] vraća 403 ProblemDetails, a ne preusmjeravanje.
/// </summary>
[ApiController]
[Route("api/v1/test/admin-only")]
[Authorize(Roles = Roles.Admin)]
public sealed class AdminOnlyTestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { ok = true });
}
