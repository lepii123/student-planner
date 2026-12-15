using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// CMS obavijesti za Urednika i Admina (PLAN 9.2, 10.2, D49). Ulogu provjerava [Authorize(Roles)]
/// na kontroleru; svi vide sve obavijesti, a mijenjati ih smiju samo autor i Admin (tuđa → 403,
/// D64). Nova obavijest je skica; slug nastaje iz naslova pri stvaranju i više se ne mijenja.
/// </summary>
public sealed class AdminAnnouncementService(
    AppDbContext db, AnnouncementImageStorage imageStorage, TimeProvider timeProvider)
{
    /// <summary>Svi statusi, zadnje mijenjane prve (D50): Urednik obično nastavlja ono na čemu je radio.</summary>
    public async Task<PagedResponse<AdminAnnouncementListItemResponse>> GetPageAsync(AdminAnnouncementFilter filter)
    {
        var announcements = db.Announcements.AsNoTracking();
        if (filter.Status is { } status)
        {
            announcements = announcements.Where(a => a.Status == status);
        }
        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            announcements = announcements.Where(a => a.Category!.Slug == filter.Category);
        }
        announcements = AnnouncementSearch.Apply(announcements, filter.Search);

        var totalCount = await announcements.CountAsync();
        var items = await announcements
            .OrderByDescending(a => a.UpdatedAtUtc).ThenByDescending(a => a.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(AnnouncementMapping.ToAdminListItem)
            .ToListAsync();
        return new PagedResponse<AdminAnnouncementListItemResponse>(items, filter.Page, filter.PageSize, totalCount);
    }

    public async Task<ServiceResult<AdminAnnouncementResponse>> GetAsync(int id)
    {
        var announcement = await db.Announcements.AsNoTracking()
            .Where(a => a.Id == id)
            .Select(AnnouncementMapping.ToAdminResponse)
            .SingleOrDefaultAsync();
        return announcement is null
            ? ServiceResult<AdminAnnouncementResponse>.NotFound()
            : ServiceResult<AdminAnnouncementResponse>.Ok(announcement);
    }

    /// <summary>Nova skica; autor je prijavljeni korisnik (iz claimsa).</summary>
    public async Task<ServiceResult<AdminAnnouncementResponse>> CreateAsync(string authorId, SaveAnnouncementRequest request)
    {
        if (await ValidateAsync(request) is { } invalid)
        {
            return invalid;
        }

        var now = UtcNow();
        var announcement = new Announcement
        {
            AuthorId = authorId,
            Status = AnnouncementStatus.Draft,
            Slug = await AnnouncementSlugs.UniqueAsync(db, request.Title.Trim()),
            CreatedAtUtc = now,
        };
        Apply(announcement, request, now);
        db.Announcements.Add(announcement);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (MySqlErrors.IsDuplicateKey(ex))
        {
            // Istovremeni zahtjev sa sličnim naslovom zauzeo je isti slug između provjere i spremanja.
            return ServiceResult<AdminAnnouncementResponse>.Conflict(
                "Another announcement with the same slug was just created. Try again.");
        }
        return await GetAsync(announcement.Id);
    }

    /// <summary>Mijenja naslov, sažetak, sadržaj i kategoriju u bilo kojem statusu; slug ostaje (D49).</summary>
    public async Task<ServiceResult<AdminAnnouncementResponse>> UpdateAsync(
        int id, CmsUser user, SaveAnnouncementRequest request)
    {
        var announcement = await db.Announcements.SingleOrDefaultAsync(a => a.Id == id);
        if (announcement is null)
        {
            return ServiceResult<AdminAnnouncementResponse>.NotFound();
        }
        if (!AnnouncementRules.CanModify(announcement.AuthorId, user))
        {
            return ServiceResult<AdminAnnouncementResponse>.Forbidden();
        }
        if (await ValidateAsync(request) is { } invalid)
        {
            return invalid;
        }

        Apply(announcement, request, UtcNow());
        await db.SaveChangesAsync();
        return await GetAsync(id);
    }

    public async Task<ServiceResult> DeleteAsync(int id, CmsUser user)
    {
        var announcement = await db.Announcements.SingleOrDefaultAsync(a => a.Id == id);
        if (announcement is null)
        {
            return ServiceResult.NotFound();
        }
        if (!AnnouncementRules.CanModify(announcement.AuthorId, user))
        {
            return ServiceResult.Forbidden();
        }

        db.Announcements.Remove(announcement);
        await db.SaveChangesAsync();
        imageStorage.Delete(announcement.ImagePath); // tek kad je obavijest stvarno obrisana (D53)
        return ServiceResult.Ok();
    }

    /// <summary>Skica ili povučena → objavljena; PublishedAtUtc = sada, i pri ponovnoj objavi (D49).</summary>
    public Task<ServiceResult<AdminAnnouncementResponse>> PublishAsync(int id, CmsUser user) =>
        ChangeStatusAsync(id, user, AnnouncementRules.CanPublish, AnnouncementStatus.Published,
            "Only a draft or withdrawn announcement can be published.");

    /// <summary>Objavljena → povučena; studenti je više ne vide.</summary>
    public Task<ServiceResult<AdminAnnouncementResponse>> WithdrawAsync(int id, CmsUser user) =>
        ChangeStatusAsync(id, user, AnnouncementRules.CanWithdraw, AnnouncementStatus.Withdrawn,
            "Only a published announcement can be withdrawn.");

    // --- pomoćne metode ---

    private async Task<ServiceResult<AdminAnnouncementResponse>> ChangeStatusAsync(
        int id, CmsUser user, Func<AnnouncementStatus, bool> allowed, AnnouncementStatus newStatus,
        string conflictDetail)
    {
        var announcement = await db.Announcements.SingleOrDefaultAsync(a => a.Id == id);
        if (announcement is null)
        {
            return ServiceResult<AdminAnnouncementResponse>.NotFound();
        }
        if (!AnnouncementRules.CanModify(announcement.AuthorId, user))
        {
            return ServiceResult<AdminAnnouncementResponse>.Forbidden();
        }
        if (!allowed(announcement.Status))
        {
            return ServiceResult<AdminAnnouncementResponse>.Conflict(conflictDetail);
        }

        var now = UtcNow();
        announcement.Status = newStatus;
        announcement.UpdatedAtUtc = now;
        if (newStatus == AnnouncementStatus.Published)
        {
            announcement.PublishedAtUtc = now;
        }
        await db.SaveChangesAsync();
        return await GetAsync(id);
    }

    private static void Apply(Announcement announcement, SaveAnnouncementRequest request, DateTime now)
    {
        announcement.Title = request.Title.Trim();
        announcement.Summary = request.Summary.Trim();
        announcement.Content = request.Content.Trim();
        announcement.CategoryId = request.CategoryId!.Value;
        announcement.UpdatedAtUtc = now;
    }

    /// <summary>
    /// Naslov bez razmaka na rubovima ima barem 3 znaka i slovo ili brojku (inače nema sluga);
    /// kategorija postoji. Sve greške odjednom, uz polje na koje se odnose.
    /// </summary>
    private async Task<ServiceResult<AdminAnnouncementResponse>?> ValidateAsync(SaveAnnouncementRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        var title = request.Title.Trim();
        if (title.Length < 3)
        {
            errors[nameof(SaveAnnouncementRequest.Title)] = ["Title must be at least 3 characters long."];
        }
        else if (AnnouncementSlugs.FromTitle(title).Length == 0)
        {
            errors[nameof(SaveAnnouncementRequest.Title)] = ["Title must contain at least one letter or digit."];
        }
        if (!await db.AnnouncementCategories.AnyAsync(c => c.Id == request.CategoryId))
        {
            errors[nameof(SaveAnnouncementRequest.CategoryId)] = ["Category does not exist."];
        }
        return errors.Count == 0 ? null : ServiceResult<AdminAnnouncementResponse>.Invalid(errors);
    }

    private DateTime UtcNow() => timeProvider.GetUtcNow().UtcDateTime;
}
