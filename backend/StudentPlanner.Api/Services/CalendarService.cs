using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Integrations.GoogleCalendar;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Kalendar prijavljenog korisnika za raspon datuma (PLAN 4.1 primjer toka, 7.5, 9.2, D43): spaja
/// vlastite događaje, rokove zadataka, generirana predavanja i Google događaje (D58) u jedan oblik.
/// Svaki upit filtrira po UserId, pa korisnik vidi samo svoje.
/// </summary>
public sealed class CalendarService(AppDbContext db, UserClock clock, GoogleCalendarSource googleSource)
{
    /// <summary>Najdulji raspon jednog upita (9.2): dva mjeseca, dovoljno za mjesečni prikaz.</summary>
    public const int MaxRangeDays = 62;

    public async Task<ServiceResult<CalendarResponse>> GetAsync(
        string userId, CalendarQuery query, CancellationToken cancellationToken = default)
    {
        // Nisu null: [Required] je već odbio upit bez njih (400 prije servisa).
        var from = query.From!.Value;
        var to = query.To!.Value;
        if (Validate(from, to) is { } invalid)
        {
            return invalid;
        }

        var zone = await clock.ZoneAsync(userId);
        var entries = await EntriesAsync(userId, from, to, zone);
        // Google samo u kalendaru, ne i na dashboardu (D56); nikad ne ruši kalendar (11.5).
        var google = await googleSource.GetAsync(userId, from, to, zone, cancellationToken);
        entries.AddRange(google.Entries);
        return ServiceResult<CalendarResponse>.Ok(new CalendarResponse(
            CalendarItems.InOrder(entries), new CalendarSourcesResponse(google.Status, google.FetchedAtUtc)));
    }

    /// <summary>
    /// Stavke vlastitih izvora (bez Googlea) za već provjeren raspon [from, to), poredane (D43).
    /// Koristi je dashboard za današnji raspored, s jednim danom.
    /// </summary>
    public async Task<List<CalendarItemResponse>> ItemsAsync(
        string userId, DateOnly from, DateOnly to, TimeZoneInfo zone) =>
        CalendarItems.InOrder(await EntriesAsync(userId, from, to, zone));

    private async Task<List<CalendarItems.Entry>> EntriesAsync(
        string userId, DateOnly from, DateOnly to, TimeZoneInfo zone)
    {
        var entries = new List<CalendarItems.Entry>();
        entries.AddRange(await EventItemsAsync(userId, from, to, zone));
        entries.AddRange(await DeadlineItemsAsync(userId, from, to, zone, clock.NowIn(zone)));
        entries.AddRange(await LectureItemsAsync(userId, from, to, zone));
        return entries;
    }

    /// <summary>"to" poslije "from", najviše 62 dana, godine kao kod događaja (D42).</summary>
    private static ServiceResult<CalendarResponse>? Validate(DateOnly from, DateOnly to)
    {
        if (from.Year is < EventRules.MinYear or > EventRules.MaxYear)
        {
            return ServiceResult<CalendarResponse>.Invalid(
                nameof(CalendarQuery.From), $"From must be between years {EventRules.MinYear} and {EventRules.MaxYear}.");
        }
        if (to <= from)
        {
            return ServiceResult<CalendarResponse>.Invalid(nameof(CalendarQuery.To), "To must be after From.");
        }
        if (to.DayNumber - from.DayNumber > MaxRangeDays)
        {
            return ServiceResult<CalendarResponse>.Invalid(
                nameof(CalendarQuery.To), $"The range can be at most {MaxRangeDays} days.");
        }
        return null;
    }

    /// <summary>
    /// Događaji koji se preklapaju s rasponom, i oni koji su počeli ranije. Događaj traje najviše
    /// 14 dana (D42), pa uvjet na početak ograničava upit na indeks (UserId, StartAtUtc).
    /// </summary>
    private async Task<IEnumerable<CalendarItems.Entry>> EventItemsAsync(
        string userId, DateOnly from, DateOnly to, TimeZoneInfo zone)
    {
        var fromUtc = LocalTimeConverter.ToUtc(from, TimeOnly.MinValue, zone);
        var toUtc = LocalTimeConverter.ToUtc(to, TimeOnly.MinValue, zone);
        var earliestStart = fromUtc - EventRules.MaxDuration;

        var events = await db.CalendarEvents.AsNoTracking()
            .Where(e => e.UserId == userId
                && e.StartAtUtc >= earliestStart && e.StartAtUtc < toUtc && e.EndAtUtc > fromUtc)
            .ToListAsync();
        return events.Select(e => CalendarItems.FromEvent(e, zone));
    }

    /// <summary>Rokovi u rasponu: otvoreni i završeni (prikazuju se prekriženo), otkazani ne (D43).</summary>
    private async Task<IEnumerable<CalendarItems.Entry>> DeadlineItemsAsync(
        string userId, DateOnly from, DateOnly to, TimeZoneInfo zone, DateTime nowLocal)
    {
        var tasks = await db.TaskItems.AsNoTracking()
            .Include(t => t.Course)
            .Where(t => t.UserId == userId && t.Status != TaskItemStatus.Cancelled
                && t.DueDate >= from && t.DueDate < to)
            .ToListAsync();
        return tasks.Select(task => CalendarItems.FromTask(task, zone, nowLocal));
    }

    /// <summary>
    /// Predavanja svih semestara čija se nastava preklapa s rasponom (D43); datume generira
    /// LectureOccurrences, samo između početka i kraja nastave.
    /// </summary>
    /// <remarks>Parametri nisu "from"/"to" jer je "from" ključna riječ LINQ upita ispod.</remarks>
    private async Task<IEnumerable<CalendarItems.Entry>> LectureItemsAsync(
        string userId, DateOnly rangeFrom, DateOnly rangeTo, TimeZoneInfo zone)
    {
        var rows = await (
                from slot in db.CourseScheduleSlots
                join course in db.Courses on slot.CourseId equals course.Id
                join semester in db.Semesters on course.SemesterId equals semester.Id
                where course.UserId == userId && semester.StartDate < rangeTo && semester.EndDate >= rangeFrom
                select new CalendarItems.LectureRow(
                    slot, course.Id, course.Name, course.Color, semester.StartDate, semester.EndDate))
            .AsNoTracking()
            .ToListAsync();

        return rows.SelectMany(row => LectureOccurrences
            .Dates(row.Slot.DayOfWeek, row.Slot.Recurrence, row.SemesterStart, row.SemesterEnd, rangeFrom, rangeTo)
            .Select(date => CalendarItems.FromLecture(row, date, zone)));
    }
}
