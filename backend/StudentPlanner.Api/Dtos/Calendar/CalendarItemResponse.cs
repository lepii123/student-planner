using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Calendar;

/// <summary>
/// Jedna stavka kalendara, isti oblik za sve izvore (PLAN 9.2, D43). Polja koja ne vrijede za
/// izvor su null (npr. Kind samo za predavanje, Status samo za rok).
/// </summary>
/// <param name="Id">Jedinstven u odgovoru: "event:12", "task:42", "slot:7:2026-11-24", "google:abc123".</param>
/// <param name="SourceId">Id zapisa izvora (događaja, zadatka, termina) za link ili uređivanje.</param>
/// <param name="Start">Cjelodnevno: lokalni datum "2026-11-28"; inače UTC "2026-11-28T09:00:00Z".</param>
/// <param name="End">Kraj (isti format) ili null za rok s vremenom (rok je trenutak, ne trajanje).</param>
/// <param name="Color">Boja kolegija (rok, predavanje); null za vlastiti i Google događaj.</param>
/// <param name="HtmlLink">Samo Google: poveznica "Otvori u Google Calendaru" (11.2); ostali izvori null.</param>
public sealed record CalendarItemResponse(
    string Id,
    CalendarSource Source,
    int? SourceId,
    string Title,
    string Start,
    string? End,
    bool AllDay,
    bool Editable,
    int? CourseId,
    string? Color,
    EventCategory? Category,
    ScheduleKind? Kind,
    string? Location,
    TaskItemStatus? Status,
    bool? IsOverdue,
    string? HtmlLink = null);
