using System.Globalization;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using GoogleCalendarApi = Google.Apis.Calendar.v3.CalendarService;

namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Pravi dohvat Google događaja (PLAN 11.2, 11.5). Singleton s JEDNIM Google CalendarService-om
/// (i jednim HTTP klijentom) za cijelu aplikaciju; svaki zahtjev dobiva svoj UserCredential kroz
/// request.Credential. Refresh token → access token radi isti flow kao povezivanje. Osvježavanje
/// tokena i dohvat imaju zajednički timeout 5 s.
/// </summary>
public sealed class GoogleEventsClient(GoogleOAuthClient oauth) : IGoogleEventsClient, IDisposable
{
    /// <summary>Najviše događaja u jednom odgovoru (Googleov maksimum za jednu stranicu); 62 dana ih nemaju toliko.</summary>
    public const int MaxEvents = 2500;

    private readonly Lazy<GoogleCalendarApi> calendar = new(() => new GoogleCalendarApi(
        new BaseClientService.Initializer { ApplicationName = "StudentPlanner" }));

    public async Task<IReadOnlyList<GoogleEvent>> ListEventsAsync(
        string refreshToken, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        using var timeout = GoogleOAuthClient.WithTimeout(cancellationToken);

        var request = calendar.Value.Events.List("primary");
        // Bez access tokena credential ga prvo osvježi iz refresh tokena (invalid_grant = opozvan).
        request.Credential = new UserCredential(
            oauth.Flow, GoogleOAuthClient.FlowUserId, new TokenResponse { RefreshToken = refreshToken });
        request.TimeMinDateTimeOffset = new DateTimeOffset(fromUtc, TimeSpan.Zero);
        request.TimeMaxDateTimeOffset = new DateTimeOffset(toUtc, TimeSpan.Zero);
        request.SingleEvents = true; // ponavljajući događaji kao pojedinačni termini
        request.ShowDeleted = false;
        request.MaxResults = MaxEvents;
        // Samo polja koja kalendar koristi (manji odgovor).
        request.Fields = "items(id,status,summary,location,htmlLink,start,end,attendees(self,responseStatus))";

        try
        {
            var events = await request.ExecuteAsync(timeout.Token);
            return (events.Items ?? [])
                .Where(e => e.Status != "cancelled")
                .Select(ToGoogleEvent)
                .ToList();
        }
        catch (TokenResponseException ex) when (ex.Error?.Error == "invalid_grant")
        {
            throw new GoogleTokenRevokedException(ex);
        }
        catch (Exception ex) when (GoogleOAuthClient.IsUnavailable(ex, cancellationToken))
        {
            throw new GoogleUnavailableException(ex);
        }
    }

    public void Dispose()
    {
        if (calendar.IsValueCreated)
        {
            calendar.Value.Dispose();
        }
    }

    private static GoogleEvent ToGoogleEvent(Event e) => new(
        e.Id,
        e.Summary,
        e.Start?.DateTimeDateTimeOffset?.UtcDateTime,
        e.End?.DateTimeDateTimeOffset?.UtcDateTime,
        ParseDate(e.Start?.Date),
        ParseDate(e.End?.Date),
        e.Location,
        e.HtmlLink,
        Declined: e.Attendees?.Any(a => a.Self == true && a.ResponseStatus == "declined") == true);

    private static DateOnly? ParseDate(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;
}
