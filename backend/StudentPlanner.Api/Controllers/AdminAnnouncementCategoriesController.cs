using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>
/// CMS kategorija obavijesti (PLAN 9.2, 10.2, D48): čitanje Urednik i Admin (Urednik bira kategoriju
/// u formi), a stvaranje, preimenovanje i brisanje samo Admin (D64).
/// </summary>
/// <remarks>
/// Uloga na razini klase vrijedi za svaku metodu (neprijavljeni 401, Student 403); izmjene uz nju
/// traže i ulogu Admin (oba atributa moraju proći), pa Urednik dobiva 403.
/// POST/PUT/DELETE dokumentiraju i 400 jer ga vraća provjera X-Requested-With (9.1).
/// </remarks>
[Route("api/v1/admin/announcement-categories")]
[Authorize(Roles = Roles.EditorOrAdmin)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
public sealed class AdminAnnouncementCategoriesController(AnnouncementCategoryService categoryService)
    : ApiControllerBase
{
    /// <summary>Sve kategorije, abecedno, s brojem obavijesti.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<AdminCategoryResponse>>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<IReadOnlyList<AdminCategoryResponse>>> GetAll() =>
        Ok(await categoryService.GetAllForAdminAsync());

    /// <summary>Jedna kategorija s brojem obavijesti.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<AdminCategoryResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<AdminCategoryResponse>> GetById(int id)
    {
        var result = await categoryService.GetAsync(id);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<AdminCategoryResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<AdminCategoryResponse>> Create(SaveCategoryRequest request)
    {
        var result = await categoryService.CreateAsync(request);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    /// <summary>Preimenovanje; slug se ne mijenja (D48).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<AdminCategoryResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<AdminCategoryResponse>> Update(int id, SaveCategoryRequest request)
    {
        var result = await categoryService.UpdateAsync(id, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>Kategorija s obavijestima (bilo kojeg statusa) se ne briše: 409 (8.3).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await categoryService.DeleteAsync(id);
        return result.Succeeded ? NoContent() : Failure(result);
    }
}
