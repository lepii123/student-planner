using StudentPlanner.Api.Dtos.Dashboard;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Pravila dashboarda (PLAN 7.3, 7.4, D45) bez baze, da se mogu unit testirati. „Kasni“ i „hitno“
/// su u TaskRules/TaskQuery (7.2), jer ih koristi i popis zadataka.
/// </summary>
public static class DashboardRules
{
    /// <summary>Koliko hitnih zadataka dashboard prikazuje (7.2); ostali su iza „Prikaži sve (N)“.</summary>
    public const int UrgentShown = 6;

    /// <summary>Koliko najbližih ispita dashboard prikazuje (7.4).</summary>
    public const int ExamsShown = 3;

    /// <summary>Razdoblje metrike „predano na vrijeme“ (7.3).</summary>
    public const int OnTimeWindowDays = 30;

    /// <summary>Završen zadatak s rokom: rok i trenutak završetka (UTC) za „predano na vrijeme“.</summary>
    public sealed record CompletedDeadline(DateOnly DueDate, TimeOnly? DueTime, DateTime CompletedAtUtc);

    /// <summary>
    /// Ispiti za odbrojavanje (7.4): otvoreni ispiti i kolokviji s rokom danas ili kasnije (po datumu,
    /// pa današnji ostaje „danas“ i kad mu je vrijeme prošlo), najbliži prvi; bez vremena = kraj dana (7.1).
    /// Upit radi i nad bazom (EF) i nad listom u testu.
    /// </summary>
    public static IQueryable<TaskItem> Exams(IQueryable<TaskItem> tasks, DateOnly today) =>
        tasks
            .Where(t => (t.Status == TaskItemStatus.Todo || t.Status == TaskItemStatus.InProgress)
                && (t.Type == TaskType.Exam || t.Type == TaskType.Colloquium)
                && t.DueDate >= today)
            .OrderBy(t => t.DueDate)
            .ThenBy(t => t.DueTime == null)
            .ThenBy(t => t.DueTime)
            .ThenBy(t => t.Id)
            .Take(ExamsShown);

    /// <summary>
    /// Završen na vrijeme = završen prije nego što je rok prošao (7.1): rok bez vremena vrijedi do
    /// kraja dana, rok s vremenom do tog trenutka (10:00:00) uključivo; završetak se sprema sa
    /// sekundama, pa je 10:00:30 već kasno, kao i „kasni“ na popisu. Završetak se gleda u zoni korisnika.
    /// </summary>
    public static bool IsOnTime(CompletedDeadline task, TimeZoneInfo zone) =>
        !TaskRules.IsDuePassed(task.DueDate, task.DueTime, ToLocal(task.CompletedAtUtc, zone));

    /// <summary>Predano na vrijeme (7.3): broj, koliko na vrijeme i zaokruženi postotak (null bez podataka).</summary>
    public static OnTimeResponse OnTime(IReadOnlyCollection<CompletedDeadline> completed, TimeZoneInfo zone)
    {
        var onTime = completed.Count(task => IsOnTime(task, zone));
        return new OnTimeResponse(completed.Count, onTime, Percent(onTime, completed.Count));
    }

    /// <summary>Cijeli postotak (0,5 se zaokružuje prema gore); null kad nema ničega za brojati.</summary>
    public static int? Percent(int part, int total) =>
        total == 0 ? null : (int)Math.Round(100.0 * part / total, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Završeno po danima tekućeg tjedna (7.3): uvijek 7 dana od ponedjeljka, svaki trenutak završetka
    /// ide u svoj lokalni dan; dani bez završenih imaju 0, a trenuci izvan tjedna se ne broje.
    /// </summary>
    public static List<WeekDayResponse> Week(DateOnly today, IEnumerable<DateTime> completedAtUtc, TimeZoneInfo zone)
    {
        var monday = LectureOccurrences.MondayOf(today);
        var perDay = completedAtUtc
            .Select(utc => DateOnly.FromDateTime(ToLocal(utc, zone)))
            .CountBy(day => day)
            .ToDictionary();
        return Enumerable.Range(0, 7)
            .Select(offset => monday.AddDays(offset))
            .Select(day => new WeekDayResponse(day, perDay.GetValueOrDefault(day)))
            .ToList();
    }

    // Iz baze DateTime dolazi bez oznake (Unspecified), a vrijednost je UTC (8.1).
    private static DateTime ToLocal(DateTime utc, TimeZoneInfo zone) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone);
}
