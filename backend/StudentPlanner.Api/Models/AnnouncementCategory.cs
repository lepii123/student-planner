namespace StudentPlanner.Api.Models;

/// <summary>
/// Kategorija obavijesti, npr. „Savjeti za učenje“ (PLAN 8.1). Zajednička svima (nema vlasnika);
/// mijenjaju je Urednik i Admin. Ne može se obrisati dok ima obavijesti (8.3, 409).
/// </summary>
public sealed class AnnouncementCategory
{
    public int Id { get; set; }

    /// <summary>Jedinstven naziv (2–50 znakova).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Jedinstvena oznaka za adresu (?category=savjeti-za-ucenje). Nastaje iz naziva pri stvaranju i
    /// ne mijenja se kad se kategorija preimenuje, da postojeći linkovi ostanu ispravni (D48).
    /// </summary>
    public string Slug { get; set; } = string.Empty;
}
