namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>
/// Kategorija u CMS-u: uz naziv i slug i broj obavijesti (svih statusa), da sučelje unaprijed
/// zna da se kategorija s obavijestima ne može obrisati (8.3).
/// </summary>
public sealed record AdminCategoryResponse(int Id, string Name, string Slug, int AnnouncementCount);
