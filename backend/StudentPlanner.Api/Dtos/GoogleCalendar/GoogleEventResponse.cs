namespace StudentPlanner.Api.Dtos.GoogleCalendar;

/// <summary>Jedan Google događaj (PoC, Faza 2.5).</summary>
/// <param name="Title">Naslov; null ako ga događaj nema.</param>
/// <param name="Start">ISO 8601: trenutak (s vremenskom zonom) ili samo datum za cjelodnevni događaj.</param>
/// <param name="AllDay">Cjelodnevni događaj (Google daje samo datum).</param>
/// <param name="HtmlLink">Poveznica "Otvori u Google Calendaru".</param>
public sealed record GoogleEventResponse(string? Title, string? Start, bool AllDay, string? HtmlLink);
