using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Pravila semestra kao čiste funkcije (bez baze), da se mogu unit testirati (PLAN 7.6, D29, D32).
/// Semestar je razdoblje NASTAVE (bez ispitnih rokova). Datumi su uključivi: pon–ned × 16 = 112 dana.
/// </summary>
public static class SemesterRules
{
    public const int MinWeeks = 12;
    public const int MaxWeeks = 18;

    public static int DurationInDays(DateOnly startDate, DateOnly endDate) =>
        endDate.DayNumber - startDate.DayNumber + 1;

    /// <summary>Trajanje 12–18 tjedana (uobičajeno 16).</summary>
    public static bool HasAllowedDuration(DateOnly startDate, DateOnly endDate)
    {
        var days = DurationInDays(startDate, endDate);
        return days >= MinWeeks * 7 && days <= MaxWeeks * 7;
    }

    /// <summary>Preklapaju li se dva razdoblja (dovoljan je jedan zajednički dan).</summary>
    public static bool Overlap(DateOnly startA, DateOnly endA, DateOnly startB, DateOnly endB) =>
        startA <= endB && startB <= endA;

    public static SemesterStatus GetStatus(DateOnly startDate, DateOnly endDate, DateOnly today) =>
        today < startDate ? SemesterStatus.Upcoming
        : today > endDate ? SemesterStatus.Ended
        : SemesterStatus.Current;

    /// <summary>
    /// "Trenutni semestar" za ostatak aplikacije (popis kolegija, kalendar, dashboard): tekući;
    /// ako ga nema (ispitni rok, ljeto) najbliži nadolazeći; inače zadnji završeni; inače nijedan.
    /// Semestri se ne preklapaju, pa je tekući najviše jedan.
    /// </summary>
    public static Semester? PickCurrent(IReadOnlyCollection<Semester> semesters, DateOnly today) =>
        semesters.FirstOrDefault(s => GetStatus(s.StartDate, s.EndDate, today) == SemesterStatus.Current)
        ?? semesters.Where(s => s.StartDate > today).OrderBy(s => s.StartDate).FirstOrDefault()
        ?? semesters.Where(s => s.EndDate < today).OrderByDescending(s => s.EndDate).FirstOrDefault();
}
