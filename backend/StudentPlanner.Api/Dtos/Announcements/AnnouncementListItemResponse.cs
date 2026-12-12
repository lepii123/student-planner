namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>
/// Objavljena obavijest u popisu i na dashboardu: bez sadržaja (samo sažetak). Autor je prikazno
/// ime, ne e-mail ni Id.
/// </summary>
public sealed record AnnouncementListItemResponse(
    int Id,
    string Title,
    string Slug,
    string Summary,
    string CategoryName,
    string CategorySlug,
    string AuthorName,
    DateTime PublishedAtUtc);
