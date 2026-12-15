namespace StudentPlanner.Api.Dtos.Calendar;

/// <summary>Odgovor GET /calendar: stavke svih izvora poredane po početku i stanje vanjskih izvora (9.2).</summary>
public sealed record CalendarResponse(IReadOnlyList<CalendarItemResponse> Items, CalendarSourcesResponse Sources);

/// <summary>
/// Stanje vanjskih izvora; zasad samo Google (11.5). GoogleFetchedAtUtc je trenutak kad su prikazani
/// Google događaji stvarno dohvaćeni (mogu biti iz cachea do 5 min, D58), a null kad Google nije "ok".
/// Frontend ga prikazuje kao "ažurirano u 14:32" (D65).
/// </summary>
public sealed record CalendarSourcesResponse(GoogleSourceStatus Google, DateTime? GoogleFetchedAtUtc = null);
