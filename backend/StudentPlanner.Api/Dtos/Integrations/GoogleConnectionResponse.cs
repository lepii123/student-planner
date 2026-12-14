namespace StudentPlanner.Api.Dtos.Integrations;

/// <summary>Stanje Google veze prijavljenog korisnika (GET /integrations/google, D57).</summary>
/// <param name="Status">Ima li korisnik vezu i radi li.</param>
/// <param name="GoogleEmail">Povezani Google račun; null bez veze.</param>
/// <param name="ConnectedAtUtc">Zadnje uspješno povezivanje (UTC); null bez veze.</param>
/// <param name="Configured">Server ima Google postavke (11.3); bez njih povezivanje nije moguće.</param>
public sealed record GoogleConnectionResponse(
    GoogleConnectionState Status, string? GoogleEmail, DateTime? ConnectedAtUtc, bool Configured);
