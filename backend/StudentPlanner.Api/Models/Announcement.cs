namespace StudentPlanner.Api.Models;

/// <summary>
/// Obavijest ili savjet koji piše Urednik ili Admin, a čitaju svi prijavljeni (PLAN 8.1, O11).
/// Sadržaj je običan tekst s prelascima redova, bez HTML-a ni Markdowna (D49, 10.3).
/// Endpointi dolaze u 5.2; entitet je ovdje jer obje tablice nastaju u istoj migraciji (5.1).
/// </summary>
public sealed class Announcement
{
    public int Id { get; set; }

    /// <summary>Korisnik koji ju je napravio; uvijek iz claimsa. Svaki Urednik/Admin smije je uređivati (D49).</summary>
    public string AuthorId { get; set; } = string.Empty;

    public AppUser? Author { get; set; }

    public int CategoryId { get; set; }

    public AnnouncementCategory? Category { get; set; }

    public string Title { get; set; } = string.Empty;

    /// <summary>Jedinstven; nastaje iz naslova pri stvaranju i više se ne mijenja (D49).</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>Kratak sažetak za popis i traku na dashboardu.</summary>
    public string Summary { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    /// <summary>Relativna putanja slike u storage/uploads (5.5) ili null.</summary>
    public string? ImagePath { get; set; }

    public AnnouncementStatus Status { get; set; }

    /// <summary>Trenutak zadnje objave; postavlja se pri svakoj objavi (D49), null dok nije objavljena.</summary>
    public DateTime? PublishedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
