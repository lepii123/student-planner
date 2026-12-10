namespace StudentPlanner.Api.Dtos.Calendar;

/// <summary>Odgovor GET /calendar: stavke svih izvora poredane po početku i stanje vanjskih izvora (9.2).</summary>
public sealed record CalendarResponse(IReadOnlyList<CalendarItemResponse> Items, CalendarSourcesResponse Sources);

/// <summary>Stanje vanjskih izvora; zasad samo Google (11.5).</summary>
public sealed record CalendarSourcesResponse(GoogleSourceStatus Google);
