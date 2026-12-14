using System.Collections.Concurrent;
using StudentPlanner.Api.Integrations.GoogleCalendar;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Lažni dohvat Google događaja za sve testne API-je (ApiFactoryBase). Događaji i brojač poziva
/// vode se po refresh tokenu, a on je jedinstven po testu (kod povezivanja), pa se testovi ne miješaju.
/// Kod povezivanja koji počinje posebnim prefiksom simulira grešku.
/// </summary>
public sealed class FakeGoogleEventsClient : IGoogleEventsClient
{
    public const string RevokedPrefix = "events-revoked";
    public const string DownPrefix = "events-down";
    public const string CrashPrefix = "events-crash";

    private readonly ConcurrentDictionary<string, IReadOnlyList<GoogleEvent>> events = new();
    private readonly ConcurrentDictionary<string, int> calls = new();
    private readonly ConcurrentDictionary<string, (DateTime FromUtc, DateTime ToUtc)> lastRanges = new();

    /// <summary>Događaji koje Google vraća za vezu povezanu ovim kodom.</summary>
    public void SetEvents(string code, params GoogleEvent[] list) =>
        events[FakeGoogleOAuthClient.RefreshTokenFor(code)] = list;

    /// <summary>Koliko je puta aplikacija tražila događaje za vezu povezanu ovim kodom.</summary>
    public int CallsFor(string code) => calls.GetValueOrDefault(FakeGoogleOAuthClient.RefreshTokenFor(code));

    /// <summary>Zadnji traženi UTC raspon za vezu povezanu ovim kodom.</summary>
    public (DateTime FromUtc, DateTime ToUtc) LastRangeFor(string code) =>
        lastRanges[FakeGoogleOAuthClient.RefreshTokenFor(code)];

    public Task<IReadOnlyList<GoogleEvent>> ListEventsAsync(
        string refreshToken, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        calls.AddOrUpdate(refreshToken, 1, (_, count) => count + 1);
        lastRanges[refreshToken] = (fromUtc, toUtc);

        if (HasPrefix(refreshToken, RevokedPrefix))
        {
            throw new GoogleTokenRevokedException(new InvalidOperationException("invalid_grant"));
        }
        if (HasPrefix(refreshToken, DownPrefix))
        {
            throw new GoogleUnavailableException(new HttpRequestException("Google is down."));
        }
        if (HasPrefix(refreshToken, CrashPrefix))
        {
            throw new InvalidOperationException("Unexpected response from Google.");
        }
        return Task.FromResult(events.GetValueOrDefault(refreshToken) ?? []);
    }

    private static bool HasPrefix(string refreshToken, string prefix) =>
        refreshToken.StartsWith(FakeGoogleOAuthClient.RefreshTokenFor(prefix), StringComparison.Ordinal);
}
