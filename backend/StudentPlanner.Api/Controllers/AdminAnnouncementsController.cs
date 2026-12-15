using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>CMS obavijesti (PLAN 9.2, 10.2, D49): samo Urednik i Admin.</summary>
/// <remarks>
/// Uloga se provjerava na razini klase: neprijavljeni 401, Student 403. Tuđu obavijest Urednik
/// vidi, ali je ne smije mijenjati: servis vraća 403 (D64). POST/PUT/DELETE dokumentiraju i 400
/// jer ga vraća provjera X-Requested-With (9.1).
/// </remarks>
[Route("api/v1/admin/announcements")]
[Authorize(Roles = Roles.EditorOrAdmin)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
public sealed class AdminAnnouncementsController(
    AdminAnnouncementService adminService, AnnouncementImageService imageService) : ApiControllerBase
{
    /// <summary>Svi statusi, zadnje mijenjane prve; ?status=, ?category= i ?search= filtriraju.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResponse<AdminAnnouncementListItemResponse>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<PagedResponse<AdminAnnouncementListItemResponse>>> GetPage(
        [FromQuery] AdminAnnouncementFilter filter) =>
        Ok(await adminService.GetPageAsync(filter));

    /// <summary>Jedna obavijest u bilo kojem statusu (forma za uređivanje).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<AdminAnnouncementResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<AdminAnnouncementResponse>> GetById(int id)
    {
        var result = await adminService.GetAsync(id);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>Nova skica; 409 samo ako istovremeni zahtjev zauzme isti slug.</summary>
    [HttpPost]
    [ProducesResponseType<AdminAnnouncementResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<AdminAnnouncementResponse>> Create(SaveAnnouncementRequest request)
    {
        var result = await adminService.CreateAsync(UserId, request);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : Failure(result);
    }

    /// <summary>Izmjena u bilo kojem statusu; slug se ne mijenja (D49).</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<AdminAnnouncementResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<AdminAnnouncementResponse>> Update(int id, SaveAnnouncementRequest request)
    {
        var result = await adminService.UpdateAsync(id, CurrentCmsUser, request);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await adminService.DeleteAsync(id, CurrentCmsUser);
        return result.Succeeded ? NoContent() : Failure(result);
    }

    /// <summary>Skica ili povučena → objavljena (PublishedAtUtc = sada); već objavljena → 409.</summary>
    [HttpPost("{id:int}/publish")]
    [ProducesResponseType<AdminAnnouncementResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<AdminAnnouncementResponse>> Publish(int id)
    {
        var result = await adminService.PublishAsync(id, CurrentCmsUser);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>Objavljena → povučena; skica ili već povučena → 409.</summary>
    [HttpPost("{id:int}/withdraw")]
    [ProducesResponseType<AdminAnnouncementResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<AdminAnnouncementResponse>> Withdraw(int id)
    {
        var result = await adminService.WithdrawAsync(id, CurrentCmsUser);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>
    /// Postavlja ili zamjenjuje sliku (multipart/form-data, polje "Image"): JPEG, PNG ili WebP do 2 MB,
    /// tip po stvarnim bajtovima (D53). Pogrešan tip ili veličina → 400 uz "Image". Zahtjev veći od
    /// granice forme također daje 400 (okvir prestane čitati formu), ali bez ključa "Image".
    /// Tijelo koje nije multipart (npr. JSON) → 415 ([Consumes]).
    /// </summary>
    [HttpPost("{id:int}/image")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ImageFileRules.MaxBytes + MultipartOverheadBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ImageFileRules.MaxBytes + MultipartOverheadBytes)]
    [ProducesResponseType<AdminAnnouncementResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status415UnsupportedMediaType, "application/problem+json")]
    public async Task<ActionResult<AdminAnnouncementResponse>> UploadImage(int id, [FromForm] UploadImageRequest request)
    {
        var image = request.Image!; // [Required]: bez datoteke ovdje se ni ne stigne (400)
        await using var content = image.OpenReadStream();
        var result = await imageService.SetAsync(id, CurrentCmsUser, content, image.Length);
        return result.Succeeded ? Ok(result.Value) : Failure(result);
    }

    /// <summary>Uklanja sliku (i datoteku); obavijest bez slike također daje 204.</summary>
    [HttpDelete("{id:int}/image")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> DeleteImage(int id)
    {
        var result = await imageService.RemoveAsync(id, CurrentCmsUser);
        return result.Succeeded ? NoContent() : Failure(result);
    }

    /// <summary>Prijavljeni Urednik ili Admin; uloga iz kolačića, kao i ID.</summary>
    private CmsUser CurrentCmsUser => new(UserId, User.IsInRole(Roles.Admin));

    /// <summary>Rezerva za zaglavlja multiparta (granice, naziv polja): datoteka od točno 2 MB mora proći.</summary>
    private const long MultipartOverheadBytes = 64 * 1024;
}
