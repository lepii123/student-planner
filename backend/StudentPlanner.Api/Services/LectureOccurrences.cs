using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Datumi održavanja termina rasporeda (PLAN 7.5, D13). Termini se ne spremaju pojedinačno nego
/// se generiraju u letu: samo unutar nastave semestra i unutar traženog raspona.
/// </summary>
public static class LectureOccurrences
{
    /// <summary>
    /// Svi datumi u [from, toExclusive) i [semesterStart, semesterEnd] kad se termin održava.
    /// Parni/neparni tjedan je tjedan semestra: 1. tjedan je onaj (pon–ned) u kojem je početak.
    /// </summary>
    public static IEnumerable<DateOnly> Dates(
        Weekday day, ScheduleRecurrence recurrence,
        DateOnly semesterStart, DateOnly semesterEnd,
        DateOnly from, DateOnly toExclusive)
    {
        var first = Max(from, semesterStart);
        var last = Min(toExclusive.AddDays(-1), semesterEnd);
        var firstWeekMonday = MondayOf(semesterStart);

        // Prvi traženi dan u tjednu od "first", pa korak od 7 dana.
        for (var date = first.AddDays(DaysUntil(first, day)); date <= last; date = date.AddDays(7))
        {
            if (Matches(recurrence, WeekOfSemester(firstWeekMonday, date)))
            {
                yield return date;
            }
        }
    }

    /// <summary>Redni broj tjedna semestra (1, 2, 3…) za datum, uz ponedjeljak 1. tjedna.</summary>
    public static int WeekOfSemester(DateOnly firstWeekMonday, DateOnly date) =>
        (date.DayNumber - firstWeekMonday.DayNumber) / 7 + 1;

    /// <summary>Ponedjeljak tjedna u kojem je datum (tjedan od ponedjeljka, 6.5).</summary>
    public static DateOnly MondayOf(DateOnly date) => date.AddDays(-(IsoDay(date) - 1));

    private static bool Matches(ScheduleRecurrence recurrence, int week) => recurrence switch
    {
        ScheduleRecurrence.Weekly => true,
        ScheduleRecurrence.OddWeeks => week % 2 == 1,
        ScheduleRecurrence.EvenWeeks => week % 2 == 0,
        _ => throw new ArgumentOutOfRangeException(nameof(recurrence), recurrence, null),
    };

    /// <summary>Koliko dana od datuma do prvog traženog dana u tjednu (0–6).</summary>
    private static int DaysUntil(DateOnly date, Weekday day) => ((int)day - IsoDay(date) + 7) % 7;

    /// <summary>Ponedjeljak = 1 … nedjelja = 7, kao Weekday (System.DayOfWeek ima nedjelju = 0).</summary>
    private static int IsoDay(DateOnly date) => date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;

    private static DateOnly Max(DateOnly a, DateOnly b) => a > b ? a : b;

    private static DateOnly Min(DateOnly a, DateOnly b) => a < b ? a : b;
}
