using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>Obavijest u popisu CMS-a (svi statusi), bez sažetka i sadržaja.</summary>
public sealed record AdminAnnouncementListItemResponse(
    int Id,
    string Title,
    string Slug,
    string CategoryName,
    string AuthorName,
    AnnouncementStatus Status,
    DateTime? PublishedAtUtc,
    DateTime UpdatedAtUtc);
