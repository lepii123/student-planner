using System.Globalization;
using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>Pretvorba zapisa svakog izvora u zajednički oblik stavke kalendara (PLAN 9.2, D43).</summary>
public static class CalendarItems
{
    /// <summary>
    /// Stavka s ključem za poredak (D43): lokalni dan početka, unutar dana cjelodnevne (StartUtc =
    /// null) ispred onih s vremenom, pa UTC početak. Ključ se ne čita iz teksta Start, jer je
    /// cjelodnevni Start lokalni datum, a ostali UTC trenutak (drugi dan oko ponoći).
    /// </summary>
    public sealed record Entry(CalendarItemResponse Item, DateOnly LocalDay, DateTime? StartUtc);

    /// <summary>Stavke poredane po ključu iz Entry; Id samo da poredak bude uvijek isti.</summary>
    public static List<CalendarItemResponse> InOrder(IEnumerable<Entry> entries) => entries
        .OrderBy(e => e.LocalDay)
        .ThenBy(e => e.StartUtc.HasValue)
        .ThenBy(e => e.StartUtc)
        .ThenBy(e => e.Item.Id, StringComparer.Ordinal)
        .Select(e => e.Item)
        .ToList();

    /// <summary>Podaci termina rasporeda i njegovog kolegija i semestra, kako ih čita CalendarService.</summary>
    public sealed record LectureRow(
        CourseScheduleSlot Slot, int CourseId, string CourseName, string CourseColor,
        DateOnly SemesterStart, DateOnly SemesterEnd);

    public static Entry FromEvent(CalendarEvent e, TimeZoneInfo zone) => new(
        new CalendarItemResponse(
            $"event:{e.Id}", CalendarSource.Event, e.Id, e.Title, FormatUtc(e.StartAtUtc), FormatUtc(e.EndAtUtc),
            AllDay: false, Editable: true, e.CourseId, Color: null, e.Category, Kind: null, e.Location,
            Status: null, IsOverdue: null),
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(e.StartAtUtc, zone)),
        e.StartAtUtc);

    /// <summary>
    /// Rok: bez vremena cjelodnevna stavka na taj dan, s vremenom trenutak bez kraja. Naslov uz
    /// kraticu (ili naziv) kolegija, kao "Seminar — WP" (9.2); "kasni" računa TaskRules (7.2).
    /// </summary>
    public static Entry FromTask(TaskItem task, TimeZoneInfo zone, DateTime nowLocal)
    {
        var dueDate = task.DueDate!.Value;
        var title = task.Course is null ? task.Title : $"{task.Title} — {task.Course.Abbreviation ?? task.Course.Name}";
        DateTime? startUtc = task.DueTime is { } dueTime ? LocalTimeConverter.ToUtc(dueDate, dueTime, zone) : null;

        var item = new CalendarItemResponse(
            $"task:{task.Id}", CalendarSource.Deadline, task.Id, title,
            startUtc is null ? FormatDate(dueDate) : FormatUtc(startUtc.Value), End: null,
            AllDay: startUtc is null, Editable: false, task.CourseId, task.Course?.Color,
            Category: null, Kind: null, Location: null, task.Status, TaskRules.IsOverdue(task, nowLocal));
        return new Entry(item, dueDate, startUtc);
    }

    /// <summary>Jedan održani termin rasporeda na zadani datum (7.5); lokalno vrijeme → UTC za taj dan.</summary>
    public static Entry FromLecture(LectureRow row, DateOnly date, TimeZoneInfo zone)
    {
        var slot = row.Slot;
        var startUtc = LocalTimeConverter.ToUtc(date, slot.StartTime, zone);
        // Termin unutar preskočenog sata (npr. 02:15–03:00 u noći prelaska na ljetno) pomakne početak
        // iza kraja; kraj tada ne smije biti prije početka.
        var endUtc = Max(LocalTimeConverter.ToUtc(date, slot.EndTime, zone), startUtc);

        var item = new CalendarItemResponse(
            $"slot:{slot.Id}:{FormatDate(date)}", CalendarSource.Lecture, slot.Id, row.CourseName,
            FormatUtc(startUtc), FormatUtc(endUtc), AllDay: false, Editable: false, row.CourseId, row.CourseColor,
            Category: null, slot.Kind, slot.Location, Status: null, IsOverdue: null);
        return new Entry(item, date, startUtc);
    }

    private static DateTime Max(DateTime a, DateTime b) => a > b ? a : b;

    public static string FormatUtc(DateTime utc) => utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    public static string FormatDate(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
