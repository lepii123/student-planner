using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Kategorije obavijesti za čitanje (PLAN 9.2): svaki prijavljeni korisnik, za filtar na popisu.</summary>
[Route("api/v1/announcement-categories")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public sealed class AnnouncementCategoriesController(AnnouncementCategoryService categoryService) : ApiControllerBase
{
    /// <summary>Sve kategorije, abecedno.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CategoryResponse>>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetAll() =>
        Ok(await categoryService.GetAllAsync());
}
