using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Calendar.v3;
using Google.Apis.Services;
using Microsoft.Extensions.Options;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Dtos.GoogleCalendar;

namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Proof of concept Google OAuth toka (PLAN Faza 2.5, 11.7): adresa za prijavu u Google,
/// zamjena koda za token i 5 nadolazećih događaja iz primarnog kalendara.
/// Token se NE sprema — baca se nakon dohvata. Spremanje (enkriptirani refresh token), prikaz u
/// kalendaru i odspajanje rade se u Fazi 6, kad ovaj servis zamijeni pravi.
/// </summary>
public sealed class GoogleCalendarPocService(IOptions<GoogleOptions> options)
{
    private const int EventCount = 5;

    // Samo čitanje kalendara — minimalna dozvola (PLAN 11.2).
    private static readonly string[] Scopes = [CalendarService.Scope.CalendarReadonly];

    // Flow ne sprema tokene nigdje (nema DataStore); "userId" mu služi samo kao oznaka.
    private const string PocUserId = "poc";

    public bool IsConfigured => options.Value.IsConfigured;

    /// <summary>Googleova stranica za prijavu i dozvolu; Google se vraća na RedirectUri s kodom i state.</summary>
    public Uri BuildAuthorizationUrl(string state)
    {
        using var flow = CreateFlow();
        var request = flow.CreateAuthorizationCodeRequest(options.Value.RedirectUri);
        request.State = state;
        return request.Build();
    }

    /// <summary>
    /// Mijenja jednokratni kod za token i dohvaća nadolazeće događaje.
    /// Baca TokenResponseException ako kod ne valja, a GoogleApiException/HttpRequestException
    /// ako Google ne odgovori ispravno.
    /// </summary>
    public async Task<IReadOnlyList<GoogleEventResponse>> GetUpcomingEventsAsync(
        string code, CancellationToken cancellationToken)
    {
        using var flow = CreateFlow();
        var token = await flow.ExchangeCodeForTokenAsync(
            PocUserId, code, options.Value.RedirectUri, cancellationToken);

        using var calendar = new CalendarService(new BaseClientService.Initializer
        {
            HttpClientInitializer = new UserCredential(flow, PocUserId, token),
            ApplicationName = "StudentPlanner",
        });

        var request = calendar.Events.List("primary");
        request.TimeMinDateTimeOffset = DateTimeOffset.UtcNow;
        request.SingleEvents = true; // ponavljajući događaji kao pojedinačni termini
        request.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;
        request.MaxResults = EventCount;

        var events = await request.ExecuteAsync(cancellationToken);

        return (events.Items ?? [])
            .Select(e => new GoogleEventResponse(
                e.Summary,
                e.Start?.DateTimeDateTimeOffset?.ToString("o") ?? e.Start?.Date,
                AllDay: e.Start?.DateTimeDateTimeOffset is null,
                e.HtmlLink))
            .ToList();
    }

    private GoogleAuthorizationCodeFlow CreateFlow() => new(new GoogleAuthorizationCodeFlow.Initializer
    {
        ClientSecrets = new ClientSecrets
        {
            ClientId = options.Value.ClientId,
            ClientSecret = options.Value.ClientSecret,
        },
        Scopes = Scopes,
        // Google zadano traži access_type=offline (refresh token), ali refresh token izdaje samo pri
        // PRVOM pristanku. "consent" svaki put traži pristanak i uvijek izdaje refresh token — inače
        // bi Faza 6 za račun koji je već prošao PoC dobila token bez refresh tokena.
        Prompt = "consent",
    });
}
