namespace StudentPlanner.Api.Models;

/// <summary>Stanje veze s Google Calendarom (PLAN 8.2, 11.5).</summary>
public enum GoogleConnectionStatus
{
    /// <summary>Refresh token radi; kalendar dohvaća Google događaje.</summary>
    Connected,

    /// <summary>Google je odbio refresh token (opozvan ili istekao); korisnik se mora ponovno povezati.</summary>
    NeedsReconnect,
}
