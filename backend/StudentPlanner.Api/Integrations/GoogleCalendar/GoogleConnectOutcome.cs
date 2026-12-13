namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Ishod povezivanja; callback preusmjerava na /app/settings?google=&lt;ishod malim slovima&gt;,
/// a poruku na hrvatskom prikazuje frontend (D56).
/// </summary>
public enum GoogleConnectOutcome
{
    /// <summary>Veza spremljena.</summary>
    Connected,

    /// <summary>Korisnik je odbio ili odznačio dozvolu za kalendar.</summary>
    Denied,

    /// <summary>Neispravan ili istekao state, neispravan kod ili Google nije izdao refresh token.</summary>
    Error,

    /// <summary>Google ne odgovara ili integracija nije konfigurirana na serveru.</summary>
    Unavailable,
}
