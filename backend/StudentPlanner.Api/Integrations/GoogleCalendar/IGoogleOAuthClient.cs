namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Sve što OAuth tok traži od Googlea (PLAN 11.4). Iza sučelja je zato da integracijski testovi
/// podmetnu lažnog klijenta i nikad ne zovu pravi Google.
/// </summary>
public interface IGoogleOAuthClient
{
    /// <summary>Googleova stranica za prijavu i dozvolu; Google se vraća na RedirectUri s kodom i state.</summary>
    Uri BuildAuthorizationUrl(string state);

    /// <summary>
    /// Mijenja jednokratni kod iz callbacka za tokene.
    /// Baca GoogleCodeRejectedException (kod ne valja ili je istekao) ili GoogleUnavailableException.
    /// </summary>
    Task<GoogleToken> ExchangeCodeAsync(string code, CancellationToken cancellationToken);

    /// <summary>
    /// E-mail Google računa: id primarnog kalendara (radi s dozvolom calendar.readonly, D56).
    /// Baca GoogleUnavailableException.
    /// </summary>
    Task<string> GetAccountEmailAsync(string accessToken, CancellationToken cancellationToken);

    /// <summary>
    /// Opoziva refresh token (i time dozvolu aplikacije) kod Googlea. Token koji Google više ne
    /// prepoznaje (već opozvan ili istekao) nije greška — cilj je postignut.
    /// Baca GoogleUnavailableException.
    /// </summary>
    Task RevokeAsync(string refreshToken, CancellationToken cancellationToken);
}
