using System.Linq.Expressions;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Pretvorba obavijesti u DTO-e kao EF izrazi: Select(...) ih prevede u SQL, pa baza vraća samo
/// potrebne stupce (uz JOIN na kategoriju i autora), a ne cijele entitete.
/// </summary>
public static class AnnouncementMapping
{
    /// <summary>Samo za objavljene: one uvijek imaju PublishedAtUtc.</summary>
    public static readonly Expression<Func<Announcement, AnnouncementListItemResponse>> ToListItem =
        a => new AnnouncementListItemResponse(
            a.Id, a.Title, a.Slug, a.Summary, a.Category!.Name, a.Category.Slug, a.Author!.DisplayName,
            a.PublishedAtUtc!.Value);

    /// <summary>Samo za objavljene: one uvijek imaju PublishedAtUtc.</summary>
    public static readonly Expression<Func<Announcement, AnnouncementResponse>> ToResponse =
        a => new AnnouncementResponse(
            a.Id, a.Title, a.Slug, a.Summary, a.Content, ImageUrl(a.ImagePath), a.Category!.Name,
            a.Category.Slug, a.Author!.DisplayName, a.PublishedAtUtc!.Value);

    public static readonly Expression<Func<Announcement, AdminAnnouncementListItemResponse>> ToAdminListItem =
        a => new AdminAnnouncementListItemResponse(
            a.Id, a.Title, a.Slug, a.Category!.Name, a.AuthorId, a.Author!.DisplayName, a.Status,
            a.PublishedAtUtc, a.UpdatedAtUtc);

    public static readonly Expression<Func<Announcement, AdminAnnouncementResponse>> ToAdminResponse =
        a => new AdminAnnouncementResponse(
            a.Id, a.Title, a.Slug, a.Summary, a.Content, ImageUrl(a.ImagePath), a.CategoryId, a.Category!.Name,
            a.AuthorId, a.Author!.DisplayName, a.Status, a.PublishedAtUtc, a.CreatedAtUtc, a.UpdatedAtUtc);

    /// <summary>
    /// Ime datoteke → adresa slike (D53). Poziva se u zadnjem Selectu, pa ga EF izvrši u memoriji
    /// nad pročitanim stupcem ImagePath (ne treba ga prevesti u SQL).
    /// </summary>
    private static string? ImageUrl(string? fileName) =>
        fileName is null ? null : $"{AnnouncementImageStorage.UrlPath}/{fileName}";
}
