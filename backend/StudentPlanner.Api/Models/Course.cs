namespace StudentPlanner.Api.Models;

/// <summary>Kolegij u jednom semestru korisnika (PLAN 8.1).</summary>
public sealed class Course
{
    public int Id { get; set; }

    /// <summary>Vlasnik; uvijek iz claimsa, nikad iz zahtjeva (8.4).</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Semestar istog korisnika (8.4). Brisanje semestra briše i kolegij (D34).</summary>
    public int SemesterId { get; set; }

    /// <summary>Npr. "Baze podataka".</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Kratica za kalendar i kartice, npr. "BP" (neobavezno).</summary>
    public string? Abbreviation { get; set; }

    /// <summary>Boja kolegija u kalendaru i na karticama, "#RRGGBB" (6.1).</summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>ECTS bodovi, 1–30.</summary>
    public int Ects { get; set; }

    /// <summary>Konačna ocjena 1–5 ili null (nije ocijenjeno). Mijenja se kroz PUT /courses/{id}/grade (7.7, D47).</summary>
    public int? FinalGrade { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
