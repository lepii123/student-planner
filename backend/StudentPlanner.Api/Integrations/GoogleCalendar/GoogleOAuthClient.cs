using System.Net;
using Google;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Services;
using Microsoft.Extensions.Options;
using StudentPlanner.Api.Configuration;
using GoogleCalendarApi = Google.Apis.Calendar.v3.CalendarService;

namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Pravi Google OAuth klijent (PLAN 11.4). Singleton: GoogleAuthorizationCodeFlow je thread-safe,
/// pa jedan služi cijeloj aplikaciji. Svaki poziv prema Googleu ima timeout 5 s (11.5).
/// Googleove iznimke pretvara u GoogleCodeRejectedException / GoogleUnavailableException.
/// </summary>
public sealed class GoogleOAuthClient(IOptions<GoogleOptions> options, ILogger<GoogleOAuthClient> logger)
    : IGoogleOAuthClient, IDisposable
{
    /// <summary>Samo čitanje kalendara — minimalna dozvola (PLAN 11.2).</summary>
    public static readonly string CalendarReadonlyScope = GoogleCalendarApi.Scope.CalendarReadonly;

    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    // Flow ne sprema tokene nigdje (nema DataStore); "userId" mu je samo oznaka u zahtjevu.
    internal const string FlowUserId = "user";

    // Postavke se čitaju tek pri prvom korištenju (ne pri pokretanju), da testovi mogu podmetnuti svoje.
    private readonly Lazy<GoogleAuthorizationCodeFlow> flow = new(() => CreateFlow(options.Value));

    /// <summary>Jedan flow za cijelu aplikaciju; dijeli ga GoogleEventsClient (osvježavanje tokena).</summary>
    internal GoogleAuthorizationCodeFlow Flow => flow.Value;

    public Uri BuildAuthorizationUrl(string state)
    {
        var request = flow.Value.CreateAuthorizationCodeRequest(options.Value.RedirectUri);
        request.State = state;
        return request.Build();
    }

    public async Task<GoogleToken> ExchangeCodeAsync(string code, CancellationToken cancellationToken)
    {
        using var timeout = WithTimeout(cancellationToken);
        try
        {
            var token = await flow.Value.ExchangeCodeForTokenAsync(
                FlowUserId, code, options.Value.RedirectUri, timeout.Token);
            return new GoogleToken(token.AccessToken, token.RefreshToken, token.Scope);
        }
        // Google je odgovorio i odbio kod (npr. invalid_grant). 5xx i 429 (rate limit) su "nedostupan" (11.5).
        catch (TokenResponseException ex) when (IsCodeRejected(ex.StatusCode))
        {
            throw new GoogleCodeRejectedException(ex);
        }
        catch (Exception ex) when (IsUnavailable(ex, cancellationToken))
        {
            throw new GoogleUnavailableException(ex);
        }
    }

    public async Task<string> GetAccountEmailAsync(string accessToken, CancellationToken cancellationToken)
    {
        using var timeout = WithTimeout(cancellationToken);
        using var calendar = new GoogleCalendarApi(new BaseClientService.Initializer
        {
            HttpClientInitializer = GoogleCredential.FromAccessToken(accessToken),
            ApplicationName = "StudentPlanner",
        });
        try
        {
            var primary = await calendar.Calendars.Get("primary").ExecuteAsync(timeout.Token);
            return primary.Id;
        }
        catch (Exception ex) when (IsUnavailable(ex, cancellationToken))
        {
            throw new GoogleUnavailableException(ex);
        }
    }

    public async Task RevokeAsync(string refreshToken, CancellationToken cancellationToken)
    {
        using var timeout = WithTimeout(cancellationToken);
        try
        {
            await flow.Value.RevokeTokenAsync(FlowUserId, refreshToken, timeout.Token);
        }
        // Google je odgovorio 4xx (npr. invalid_token): token je već opozvan, istekao ili neispravan.
        // Zapisuje se bez tokena, da se u logu vidi da opoziv nije napravljen.
        catch (TokenResponseException ex) when (IsCodeRejected(ex.StatusCode))
        {
            logger.LogInformation(
                "Google nije prihvatio opoziv ({StatusCode}, {Error}); token je vjerojatno već opozvan.",
                (int?)ex.StatusCode, ex.Error?.Error);
        }
        catch (Exception ex) when (IsUnavailable(ex, cancellationToken))
        {
            throw new GoogleUnavailableException(ex);
        }
    }

    public void Dispose()
    {
        if (flow.IsValueCreated)
        {
            flow.Value.Dispose();
        }
    }

    /// <summary>Odgovor tokenskog endpointa znači "kod/token ne valja", a ne "Google nedostupan".</summary>
    public static bool IsCodeRejected(HttpStatusCode? statusCode) =>
        statusCode is null || ((int)statusCode < 500 && statusCode != HttpStatusCode.TooManyRequests);

    internal static CancellationTokenSource WithTimeout(CancellationToken cancellationToken)
    {
        var source = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        source.CancelAfter(Timeout);
        return source;
    }

    // Prekid od strane našeg klijenta (zatvorio preglednik) nije "Google nedostupan" — on se propušta.
    internal static bool IsUnavailable(Exception ex, CancellationToken cancellationToken) =>
        ex is GoogleApiException or HttpRequestException or TokenResponseException
        || (ex is OperationCanceledException && !cancellationToken.IsCancellationRequested);

    private static GoogleAuthorizationCodeFlow CreateFlow(GoogleOptions settings) => new(
        new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = new ClientSecrets
            {
                ClientId = settings.ClientId,
                ClientSecret = settings.ClientSecret,
            },
            Scopes = [CalendarReadonlyScope],
            // Google zadano traži access_type=offline (refresh token), ali refresh token izdaje samo pri
            // PRVOM pristanku. "consent" svaki put traži pristanak i uvijek izdaje refresh token — i za
            // račun koji je već povezan (npr. iz PoC-a ili prije odspajanja).
            Prompt = "consent",
        });
}
