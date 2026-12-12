using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Obavijesti i savjeti za čitanje (PLAN 9.2, O11): svaki prijavljeni, samo objavljene.</summary>
[Route("api/v1/announcements")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
public sealed class AnnouncementsController(AnnouncementService announcementService) : ApiControllerBase
{
    /// <summary>Objavljene, najnovije prve; ?category=slug filtrira (nepostojeća → prazna stranica, D50).</summary>
    [HttpGet]
    [ProducesResponseType<PagedResponse<AnnouncementListItemResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<PagedResponse<AnnouncementListItemResponse>>> GetPage(
        [FromQuery] AnnouncementFilter filter) =>
        Ok(await announcementService.GetPageAsync(filter));

    /// <summary>Objavljena obavijest sa sadržajem; skica, povučena ili nepostojeća → 404.</summary>
    [HttpGet("{slug}")]
    [ProducesResponseType<AnnouncementResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<AnnouncementResponse>> GetBySlug(string slug)
    {
        var result = await announcementService.GetBySlugAsync(slug);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }
}
