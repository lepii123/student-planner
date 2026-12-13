using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Admin;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Upravljanje korisnicima (PLAN 9.2, 10.2, D54): samo Admin.</summary>
/// <remarks>
/// Uloga se provjerava na razini klase: neprijavljeni 401, Student i Urednik 403. PATCH
/// dokumentira i 400 jer ga vraća provjera X-Requested-With (9.1). Promjena sebe ili zadnjeg
/// aktivnog Admina → 409.
/// </remarks>
[Route("api/v1/admin/users")]
[Authorize(Roles = Roles.Admin)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
public sealed class AdminUsersController(UserAdminService userAdminService) : ApiControllerBase
{
    /// <summary>Svi korisnici po imenu; ?search= traži u e-mailu i imenu.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResponse<AdminUserResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<PagedResponse<AdminUserResponse>>> GetPage([FromQuery] AdminUserFilter filter) =>
        Ok(await userAdminService.GetPageAsync(filter));

    /// <summary>Nova uloga zamjenjuje staru; korisnik je odjavljen i nakon prijave ima novu ulogu.</summary>
    [HttpPatch("{id}/role")]
    [ProducesResponseType<AdminUserResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<AdminUserResponse>> ChangeRole(string id, ChangeRoleRequest request)
    {
        var result = await userAdminService.ChangeRoleAsync(UserId, id, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>Deaktiviran korisnik je odjavljen i ne može se prijaviti; aktivacija to vraća.</summary>
    [HttpPatch("{id}/active")]
    [ProducesResponseType<AdminUserResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<AdminUserResponse>> ChangeActive(string id, ChangeActiveRequest request)
    {
        var result = await userAdminService.ChangeActiveAsync(UserId, id, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }
}
