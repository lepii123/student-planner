using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Dtos.Integrations;
using StudentPlanner.Api.Integrations.GoogleCalendar;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Google izvor u GET /calendar (PLAN 11.2, 11.5, D58): spajanje s ostalim izvorima, stanja
/// sources.google, cache i to da kalendar nikad ne pada zbog Googlea. Google je lažan.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class CalendarGoogleTests(TestWebApplicationFactory factory)
{
    // Tjedan 19.–26. 10. 2026.; 25. 10. završava ljetno računanje vremena (Zagreb +02:00 → +01:00).
    private const string From = "2026-10-19";
    private const string To = "2026-10-26";

    private static DateTime Utc(string value) => DateTime.SpecifyKind(DateTime.Parse(value), DateTimeKind.Utc);

    private static GoogleEvent Timed(string id, string start, string end, bool declined = false) => new(
        id, $"Google {id}", Utc(start), Utc(end), null, null, "Ured", $"https://calendar.google.com/event?eid={id}", declined);

    private static GoogleEvent AllDay(string id, DateOnly start, DateOnly end) => new(
        id, $"Google {id}", null, null, start, end, null, $"https://calendar.google.com/event?eid={id}", false);

    [Fact]
    public async Task Connected_MergesGoogleEventsWithOtherSourcesInOrder()
    {
        var (client, _) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = await ConnectAsync(client);
        var training = await EventApi.CreateAsync(client, EventApi.Request(
            start: Utc("2026-10-20T15:00:00"), end: Utc("2026-10-20T16:30:00")));
        Events().SetEvents(code,
            Timed("jutro", "2026-10-20T07:00:00", "2026-10-20T08:00:00"),
            AllDay("put", new DateOnly(2026, 10, 21), new DateOnly(2026, 10, 23)),
            Timed("odbijeno", "2026-10-22T09:00:00", "2026-10-22T10:00:00", declined: true));

        var calendar = await CalendarApi.GetAsync(client, From, To);

        Assert.Equal(GoogleSourceStatus.Ok, calendar.Sources.Google);
        Assert.Equal(["google:jutro", $"event:{training.Id}", "google:put"], calendar.Items.Select(i => i.Id));

        var morning = calendar.Items[0];
        Assert.Equal((CalendarSource.Google, "Google jutro", false), (morning.Source, morning.Title, morning.Editable));
        Assert.Equal(("2026-10-20T07:00:00Z", "2026-10-20T08:00:00Z", false), (morning.Start, morning.End, morning.AllDay));
        Assert.Equal(("Ured", "https://calendar.google.com/event?eid=jutro"), (morning.Location, morning.HtmlLink));
        Assert.Equal(((int?)null, (int?)null, (string?)null), (morning.SourceId, morning.CourseId, morning.Color));

        var trip = calendar.Items[2];
        Assert.Equal(("2026-10-21", "2026-10-23", true), (trip.Start, trip.End, trip.AllDay)); // kraj nije uključen
        Assert.Null(calendar.Items[1].HtmlLink); // samo Google ima poveznicu
    }

    [Fact]
    public async Task Connected_AsksGoogleForLocalRangeInUtc()
    {
        var (client, _) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = await ConnectAsync(client);

        await CalendarApi.GetAsync(client, From, To);

        // Ponoć 19. 10. po ljetnom (+02:00) i ponoć 26. 10. po zimskom (+01:00) vremenu.
        Assert.Equal((Utc("2026-10-18T22:00:00"), Utc("2026-10-25T23:00:00")), Events().LastRangeFor(code));
    }

    [Fact]
    public async Task SameRequest_IsServedFromCache()
    {
        var (client, _) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = await ConnectAsync(client);
        var before = DateTime.UtcNow;

        var first = await CalendarApi.GetAsync(client, From, To);
        var second = await CalendarApi.GetAsync(client, From, To);
        Assert.Equal(1, Events().CallsFor(code));
        // Vrijeme dohvata (D65): trenutak poziva Googlea, i iz cachea isti.
        Assert.InRange(first.Sources.GoogleFetchedAtUtc!.Value, before.AddSeconds(-1), DateTime.UtcNow);
        Assert.Equal(first.Sources.GoogleFetchedAtUtc, second.Sources.GoogleFetchedAtUtc);

        await CalendarApi.GetAsync(client, "2026-10-26", "2026-11-02"); // drugi raspon = novi dohvat
        Assert.Equal(2, Events().CallsFor(code));
    }

    [Fact]
    public async Task Reconnect_DoesNotShowCachedEventsOfOldConnection()
    {
        var (client, _) = await TestUsers.LoggedInWithIdAsync(factory);
        var oldCode = await ConnectAsync(client);
        Events().SetEvents(oldCode, Timed("stari", "2026-10-20T07:00:00", "2026-10-20T08:00:00"));
        await CalendarApi.GetAsync(client, From, To);

        var newCode = await ConnectAsync(client);
        Events().SetEvents(newCode, Timed("novi", "2026-10-20T07:00:00", "2026-10-20T08:00:00"));
        var calendar = await CalendarApi.GetAsync(client, From, To);

        Assert.Equal(["google:novi"], calendar.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task Disconnect_HidesGoogleImmediatelyEvenWithCachedEvents()
    {
        var (client, _) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = await ConnectAsync(client);
        Events().SetEvents(code, Timed("jutro", "2026-10-20T07:00:00", "2026-10-20T08:00:00"));
        await CalendarApi.GetAsync(client, From, To);

        (await client.DeleteAsync(GoogleApi.Url)).EnsureSuccessStatusCode();
        var calendar = await CalendarApi.GetAsync(client, From, To);

        Assert.Equal(GoogleSourceStatus.NotConnected, calendar.Sources.Google);
        Assert.Empty(calendar.Items);
    }

    [Fact]
    public async Task NeedsReconnect_DoesNotCallGoogle()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = await ConnectAsync(client);
        await GoogleApi.ChangeConnectionAsync(factory.Services, userId, c => c.Status = GoogleConnectionStatus.NeedsReconnect);

        var calendar = await CalendarApi.GetAsync(client, From, To);

        Assert.Equal(GoogleSourceStatus.NeedsReconnect, calendar.Sources.Google);
        Assert.Equal(0, Events().CallsFor(code));
    }

    [Fact]
    public async Task RevokedToken_MarksConnectionNeedsReconnect()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = await ConnectAsync(client, FakeGoogleEventsClient.RevokedPrefix);

        var first = await CalendarApi.GetAsync(client, From, To);
        var second = await CalendarApi.GetAsync(client, "2026-10-26", "2026-11-02");

        Assert.Equal(GoogleSourceStatus.NeedsReconnect, first.Sources.Google);
        Assert.Equal(GoogleSourceStatus.NeedsReconnect, second.Sources.Google);
        Assert.Equal(1, Events().CallsFor(code)); // stanje je trajno do ponovnog povezivanja (D58)
        var connection = await GoogleApi.ConnectionOfAsync(factory.Services, userId);
        Assert.Equal(GoogleConnectionStatus.NeedsReconnect, connection!.Status);
        Assert.Equal(GoogleConnectionState.NeedsReconnect, (await GoogleApi.GetStatusAsync(client)).Status);
    }

    [Fact]
    public async Task UnreadableToken_MarksConnectionNeedsReconnect()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = await ConnectAsync(client);
        // Kao da su ključevi Data Protectiona izgubljeni.
        await GoogleApi.ChangeConnectionAsync(factory.Services, userId, c => c.EncryptedRefreshToken = "nije-zasticeno");

        var calendar = await CalendarApi.GetAsync(client, From, To);

        Assert.Equal(GoogleSourceStatus.NeedsReconnect, calendar.Sources.Google);
        Assert.Equal(0, Events().CallsFor(code));
        Assert.Equal(GoogleConnectionStatus.NeedsReconnect, (await GoogleApi.ConnectionOfAsync(factory.Services, userId))!.Status);
    }

    [Theory]
    [InlineData(FakeGoogleEventsClient.DownPrefix)]   // Google nedostupan, timeout, 5xx, 429
    [InlineData(FakeGoogleEventsClient.CrashPrefix)]  // neočekivana greška
    public async Task GoogleFailure_CalendarStillWorksAndUnavailableIsRemembered(string prefix)
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = await ConnectAsync(client, prefix);
        var training = await EventApi.CreateAsync(client, EventApi.Request(
            start: Utc("2026-10-20T15:00:00"), end: Utc("2026-10-20T16:30:00")));

        var first = await CalendarApi.GetAsync(client, From, To);
        var second = await CalendarApi.GetAsync(client, "2026-10-26", "2026-11-02");

        Assert.Equal(GoogleSourceStatus.Unavailable, first.Sources.Google);
        Assert.Equal([$"event:{training.Id}"], first.Items.Select(i => i.Id)); // ostali izvori rade
        Assert.Equal(GoogleSourceStatus.Unavailable, second.Sources.Google);
        Assert.Null(first.Sources.GoogleFetchedAtUtc); // bez Google podataka nema ni vremena dohvata
        Assert.Equal(1, Events().CallsFor(code)); // "nedostupan" se pamti 1 min, bez novog čekanja
        // Privremena greška ne mijenja vezu.
        Assert.Equal(GoogleConnectionStatus.Connected, (await GoogleApi.ConnectionOfAsync(factory.Services, userId))!.Status);
    }

    [Fact]
    public async Task OtherUsersGoogleEvents_AreNotShown()
    {
        var (owner, _) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = await ConnectAsync(owner);
        Events().SetEvents(code, Timed("tude", "2026-10-20T07:00:00", "2026-10-20T08:00:00"));
        var (other, _) = await TestUsers.LoggedInWithIdAsync(factory);

        var calendar = await CalendarApi.GetAsync(other, From, To);

        Assert.Equal(GoogleSourceStatus.NotConnected, calendar.Sources.Google);
        Assert.Empty(calendar.Items);
    }

    [Fact]
    public async Task Dashboard_DoesNotCallGoogle()
    {
        var (client, _) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = await ConnectAsync(client);

        await DashboardApi.GetAsync(client);

        Assert.Equal(0, Events().CallsFor(code)); // Google samo u kalendaru (D56)
    }

    private static async Task<string> ConnectAsync(HttpClient client, string prefix = "ok")
    {
        var code = GoogleApi.UniqueCode(prefix);
        await GoogleApi.ConnectAsync(client, code);
        return code;
    }

    private FakeGoogleEventsClient Events() =>
        (FakeGoogleEventsClient)factory.Services.GetRequiredService<IGoogleEventsClient>();
}
