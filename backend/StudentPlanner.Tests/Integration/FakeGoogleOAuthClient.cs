using System.Collections.Concurrent;
using StudentPlanner.Api.Integrations.GoogleCalendar;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Lažni Google za sve testne API-je (ApiFactoryBase): testovi nikad ne zovu pravi Google.
/// Ponašanje ovisi samo o kodu iz callbacka (bez zajedničkog stanja među testovima):
/// posebni kodovi ispod simuliraju greške, svaki drugi kod je uspjeh s računom EmailFor(kod).
/// Opozvani tokeni se pamte (RevokedTokens); tokeni su jedinstveni po testu, pa se testovi ne miješaju.
/// </summary>
public sealed class FakeGoogleOAuthClient : IGoogleOAuthClient
{
    public const string AuthorizationEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";

    public const string InvalidCode = "invalid";
    public const string GoogleDown = "down";
    public const string EmailDown = "email-down";
    public const string NoRefreshToken = "no-refresh";
    public const string NoCalendarScope = "no-scope";

    /// <summary>Kod koji počinje ovime daje vezu čiji opoziv ne uspije (Google ne odgovara).</summary>
    public const string RevokeDownPrefix = "revoke-down";

    /// <summary>Kod koji počinje ovime daje vezu čiji opoziv baci neočekivanu iznimku (npr. HTML umjesto JSON-a).</summary>
    public const string RevokeCrashPrefix = "revoke-crash";

    /// <summary>Refresh token predug za stupac u bazi: spremanje veze ne uspije (greška baze).</summary>
    public const string HugeRefreshToken = "huge-token";

    private const string CalendarScope = "https://www.googleapis.com/auth/calendar.readonly";
    private const string AccessTokenPrefix = "access:";

    private readonly ConcurrentDictionary<string, bool> revokedTokens = new();

    public static string RefreshTokenFor(string code) => $"refresh:{code}";

    /// <summary>Refresh tokeni koje je aplikacija opozvala.</summary>
    public ICollection<string> RevokedTokens => revokedTokens.Keys;

    public static string EmailFor(string code) => $"{code}@gmail.com";

    public Uri BuildAuthorizationUrl(string state) =>
        new($"{AuthorizationEndpoint}?state={Uri.EscapeDataString(state)}");

    public Task<GoogleToken> ExchangeCodeAsync(string code, CancellationToken cancellationToken) => code switch
    {
        InvalidCode => throw new GoogleCodeRejectedException(new InvalidOperationException("invalid_grant")),
        GoogleDown => throw new GoogleUnavailableException(new HttpRequestException("Google is down.")),
        NoRefreshToken => Task.FromResult(new GoogleToken(AccessTokenPrefix + code, null, CalendarScope)),
        HugeRefreshToken => Task.FromResult(new GoogleToken(AccessTokenPrefix + code, new string('x', 5000), CalendarScope)),
        // Korisnik je na Googleovu ekranu odznačio kalendar: tok uspije, ali bez te dozvole.
        NoCalendarScope => Task.FromResult(new GoogleToken(AccessTokenPrefix + code, RefreshTokenFor(code), "openid")),
        _ => Task.FromResult(new GoogleToken(AccessTokenPrefix + code, RefreshTokenFor(code), CalendarScope)),
    };

    public Task RevokeAsync(string refreshToken, CancellationToken cancellationToken)
    {
        if (refreshToken.StartsWith(RefreshTokenFor(RevokeDownPrefix), StringComparison.Ordinal))
        {
            throw new GoogleUnavailableException(new HttpRequestException("Google is down."));
        }
        if (refreshToken.StartsWith(RefreshTokenFor(RevokeCrashPrefix), StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Unexpected response from Google.");
        }
        revokedTokens[refreshToken] = true;
        return Task.CompletedTask;
    }

    public Task<string> GetAccountEmailAsync(string accessToken, CancellationToken cancellationToken)
    {
        var code = accessToken[AccessTokenPrefix.Length..];
        return code == EmailDown
            ? throw new GoogleUnavailableException(new HttpRequestException("Google is down."))
            : Task.FromResult(EmailFor(code));
    }
}
