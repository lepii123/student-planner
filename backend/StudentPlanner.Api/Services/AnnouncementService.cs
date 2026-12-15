using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Čitanje obavijesti za sve prijavljene (PLAN 9.2, O11): samo objavljene, najnovije prve.
/// Skica i povučena obavijest za čitatelja "ne postoje" (404), kao tuđi zapis. CMS je u
/// AdminAnnouncementService.
/// </summary>
public sealed class AnnouncementService(AppDbContext db)
{
    public async Task<PagedResponse<AnnouncementListItemResponse>> GetPageAsync(AnnouncementFilter filter)
    {
        var announcements = Published();
        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            // Nepostojeći slug kategorije → prazna stranica (D50).
            announcements = announcements.Where(a => a.Category!.Slug == filter.Category);
        }
        announcements = AnnouncementSearch.Apply(announcements, filter.Search);

        var totalCount = await announcements.CountAsync();
        var items = await Newest(announcements)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(AnnouncementMapping.ToListItem)
            .ToListAsync();
        return new PagedResponse<AnnouncementListItemResponse>(items, filter.Page, filter.PageSize, totalCount);
    }

    public async Task<ServiceResult<AnnouncementResponse>> GetBySlugAsync(string slug)
    {
        var announcement = await Published()
            .Where(a => a.Slug == slug)
            .Select(AnnouncementMapping.ToResponse)
            .SingleOrDefaultAsync();
        return announcement is null
            ? ServiceResult<AnnouncementResponse>.NotFound()
            : ServiceResult<AnnouncementResponse>.Ok(announcement);
    }

    /// <summary>Najnovija objavljena obavijest za traku na dashboardu (6.2, D45) ili null.</summary>
    public Task<AnnouncementListItemResponse?> GetLatestAsync() =>
        Newest(Published()).Select(AnnouncementMapping.ToListItem).FirstOrDefaultAsync();

    private IQueryable<Announcement> Published() =>
        db.Announcements.AsNoTracking().Where(a => a.Status == AnnouncementStatus.Published);

    // Id kao drugi ključ: isti trenutak objave ne smije dati različit poredak između stranica.
    private static IQueryable<Announcement> Newest(IQueryable<Announcement> announcements) =>
        announcements.OrderByDescending(a => a.PublishedAtUtc).ThenByDescending(a => a.Id);
}
