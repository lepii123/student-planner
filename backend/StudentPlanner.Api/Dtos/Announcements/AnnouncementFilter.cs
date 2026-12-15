using System.ComponentModel.DataAnnotations;
using StudentPlanner.Api.Data.Configurations;

namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>
/// Upit GET /announcements (PLAN 9.1, 9.2): kategorija po slugu, pretraga (D64) i straničenje. Nepostojeća
/// kategorija daje praznu stranicu, ne grešku (D50): stari link na obrisanu kategoriju samo ne
/// prikaže ništa.
/// </summary>
public class AnnouncementFilter
{
    public const int SearchMaxLength = 100;

    /// <summary>Slug kategorije (?category=savjeti-za-ucenje); prazno = sve kategorije.</summary>
    [StringLength(AnnouncementCategoryConfiguration.SlugMaxLength)]
    public string? Category { get; init; }

    /// <summary>Tekst u naslovu, sažetku ili sadržaju (?search=ispit); prazno = bez pretrage.</summary>
    [StringLength(SearchMaxLength)]
    public string? Search { get; init; }

    /// <summary>Najviše 1000, kao kod zadataka: granica čuva izračun pomaka od prekoračenja int-a.</summary>
    [Range(1, 1000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}
