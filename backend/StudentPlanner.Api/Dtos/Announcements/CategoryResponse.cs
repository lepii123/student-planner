namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>Kategorija za čitanje obavijesti (filtar na popisu, GET /announcement-categories).</summary>
public sealed record CategoryResponse(int Id, string Name, string Slug);
