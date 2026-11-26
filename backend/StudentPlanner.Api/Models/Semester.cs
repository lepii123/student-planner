namespace StudentPlanner.Api.Models;

/// <summary>
/// Semestar korisnika (PLAN 8.1). Status (nadolazeći / tekući / završen) ne sprema se nego se
/// računa iz datuma i današnjeg dana (7.6, D32, SemesterRules).
/// </summary>
public sealed class Semester
{
    public int Id { get; set; }

    /// <summary>Vlasnik; uvijek iz claimsa prijavljenog korisnika, nikad iz zahtjeva (8.4).</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Npr. "Zimski semestar 2026./2027." ili vlastiti naziv uz "Drugo" (D29).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Prvi dan nastave.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Zadnji dan nastave. Pravila: EndDate &gt; StartDate, trajanje 12–18 tjedana, bez preklapanja.</summary>
    public DateOnly EndDate { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
