using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>
/// Obavijest u CMS-u (detalj, forma, odgovor na izmjene): sva polja i status. PublishedAtUtc je
/// trenutak zadnje objave (D49); ostaje i nakon povlačenja, a null je samo dok nikad nije objavljena.
/// </summary>
public sealed record AdminAnnouncementResponse(
    int Id,
    string Title,
    string Slug,
    string Summary,
    string Content,
    int CategoryId,
    string CategoryName,
    string AuthorName,
    AnnouncementStatus Status,
    DateTime? PublishedAtUtc,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
