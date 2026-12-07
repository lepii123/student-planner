namespace StudentPlanner.Api.Models;

/// <summary>
/// Termin rasporeda kolegija, npr. "ponedjeljak 10:15–12:00, predavanje, D-101" (PLAN 8.1, 7.5).
/// Sprema se samo pravilo; pojedinačni termini u kalendaru generiraju se u letu (D13, Faza 4).
/// Nema UserId: termin pripada kolegiju, a vlasništvo se provjerava preko kolegija (8.4).
/// </summary>
public sealed class CourseScheduleSlot
{
    public int Id { get; set; }

    /// <summary>Kolegij; njegovim brisanjem briše se i termin (8.3).</summary>
    public int CourseId { get; set; }

    public Weekday DayOfWeek { get; set; }

    /// <summary>Lokalno vrijeme početka (ne UTC; 10:00 ostaje 10:00 i kod promjene vremena, 7.5).</summary>
    public TimeOnly StartTime { get; set; }

    /// <summary>Lokalno vrijeme kraja; mora biti nakon početka.</summary>
    public TimeOnly EndTime { get; set; }

    public ScheduleKind Kind { get; set; }

    public ScheduleRecurrence Recurrence { get; set; }

    /// <summary>Dvorana ili mjesto, npr. "D-101" (neobavezno).</summary>
    public string? Location { get; set; }
}
