using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>
/// Obavijest u popisu CMS-a (svi statusi), bez sažetka i sadržaja. AuthorId služi frontendu da
/// Uredniku ne nudi izmjene tuđih obavijesti (D64); backend to ionako provjerava (403).
/// </summary>
public sealed record AdminAnnouncementListItemResponse(
    int Id,
    string Title,
    string Slug,
    string CategoryName,
    string AuthorId,
    string AuthorName,
    AnnouncementStatus Status,
    DateTime? PublishedAtUtc,
    DateTime UpdatedAtUtc);
