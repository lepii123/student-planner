namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Jedan Google događaj kako ga koristi kalendar (PLAN 11.2), bez Googleovih tipova. Događaj s
/// vremenom ima StartUtc/EndUtc, cjelodnevni StartDate/EndDate (EndDate je dan NAKON zadnjeg dana,
/// kao kod Googlea i FullCalendara).
/// </summary>
/// <param name="Declined">Korisnik je odbio poziv; takav se ne prikazuje (D58).</param>
public sealed record GoogleEvent(
    string Id,
    string? Title,
    DateTime? StartUtc,
    DateTime? EndUtc,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? Location,
    string? HtmlLink,
    bool Declined);
