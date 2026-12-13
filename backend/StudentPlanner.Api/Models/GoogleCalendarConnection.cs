namespace StudentPlanner.Api.Models;

/// <summary>
/// Veza korisnika s njegovim Google Calendarom (PLAN 8.1, 11.4). Najviše jedna po korisniku.
/// Sprema se samo enkriptirani refresh token; Google događaji se nikad ne spremaju u bazu.
/// </summary>
public sealed class GoogleCalendarConnection
{
    public int Id { get; set; }

    /// <summary>Vlasnik; uvijek iz claimsa, nikad iz zahtjeva. Jedinstven (8.4).</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Google račun čiji se kalendar čita (id primarnog kalendara, D56).</summary>
    public string GoogleEmail { get; set; } = string.Empty;

    /// <summary>Refresh token zaštićen kroz ASP.NET Data Protection (GoogleTokenProtector, 10.3).</summary>
    public string EncryptedRefreshToken { get; set; } = string.Empty;

    public GoogleConnectionStatus Status { get; set; }

    /// <summary>Zadnje uspješno povezivanje (ponovno povezivanje ga osvježava).</summary>
    public DateTime ConnectedAtUtc { get; set; }
}
