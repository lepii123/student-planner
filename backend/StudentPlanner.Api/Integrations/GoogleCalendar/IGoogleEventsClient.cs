namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Dohvat događaja primarnog Google kalendara (PLAN 11.2). Iza sučelja je zato da integracijski
/// testovi podmetnu lažnog klijenta i nikad ne zovu pravi Google.
/// </summary>
public interface IGoogleEventsClient
{
    /// <summary>
    /// Događaji koji se preklapaju s [fromUtc, toUtc), ponavljajući kao pojedinačni termini.
    /// Baca GoogleTokenRevokedException (refresh token opozvan ili istekao) ili GoogleUnavailableException.
    /// </summary>
    Task<IReadOnlyList<GoogleEvent>> ListEventsAsync(
        string refreshToken, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken);
}
