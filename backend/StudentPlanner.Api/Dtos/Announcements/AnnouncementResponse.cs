namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>
/// Objavljena obavijest za čitanje (GET /announcements/{slug}), sa sadržajem (običan tekst, D49)
/// i adresom slike ("/uploads/….png") ili null (D53).
/// </summary>
public sealed record AnnouncementResponse(
    int Id,
    string Title,
    string Slug,
    string Summary,
    string Content,
    string? ImageUrl,
    string CategoryName,
    string CategorySlug,
    string AuthorName,
    DateTime PublishedAtUtc);
