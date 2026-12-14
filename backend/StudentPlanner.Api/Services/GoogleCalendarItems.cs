using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Integrations.GoogleCalendar;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Google događaji → stavke kalendara (PLAN 9.2, 11.2, D58): samo za čitanje, bez boje i kolegija,
/// s poveznicom htmlLink. Odbijeni pozivi se ne prikazuju.
/// </summary>
public static class GoogleCalendarItems
{
    public static List<CalendarItems.Entry> ToEntries(
        IEnumerable<GoogleEvent> events, DateOnly from, DateOnly to, TimeZoneInfo zone) => events
        .Where(e => !e.Declined)
        .Select(e => ToEntry(e, from, to, zone))
        .OfType<CalendarItems.Entry>()
        .ToList();

    /// <summary>Stavka za jedan događaj ili null ako se ne prikazuje (cjelodnevni izvan raspona, bez početka).</summary>
    public static CalendarItems.Entry? ToEntry(GoogleEvent e, DateOnly from, DateOnly to, TimeZoneInfo zone)
    {
        if (e.StartUtc is { } startUtc)
        {
            var endUtc = e.EndUtc is { } end && end > startUtc ? end : startUtc;
            var item = Item(e, CalendarItems.FormatUtc(startUtc), CalendarItems.FormatUtc(endUtc), allDay: false);
            return new CalendarItems.Entry(
                item, DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(startUtc, zone)), startUtc);
        }

        if (e.StartDate is { } startDate)
        {
            // Kraj je dan NAKON zadnjeg dana (Google, FullCalendar); bez kraja događaj traje jedan dan.
            var endDate = e.EndDate is { } end && end > startDate ? end : startDate.AddDays(1);
            // Google raspon tumači u zoni svog kalendara, pa na rubu zna vratiti dan izvan [from, to).
            if (startDate >= to || endDate <= from)
            {
                return null;
            }
            var item = Item(e, CalendarItems.FormatDate(startDate), CalendarItems.FormatDate(endDate), allDay: true);
            return new CalendarItems.Entry(item, startDate, StartUtc: null);
        }

        return null;
    }

    // Naslov bez teksta ostaje prazan: "(bez naslova)" na hrvatskom prikazuje frontend (D19).
    private static CalendarItemResponse Item(GoogleEvent e, string start, string end, bool allDay) => new(
        $"google:{e.Id}", CalendarSource.Google, SourceId: null, (e.Title ?? string.Empty).Trim(),
        start, end, allDay, Editable: false, CourseId: null, Color: null, Category: null, Kind: null,
        e.Location, Status: null, IsOverdue: null, e.HtmlLink);
}
