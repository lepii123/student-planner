using System.Net;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Controllers;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Integrations.GoogleCalendar;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Povezivanje s Google Calendarom (PLAN 11.4, D56): connect postavlja zaštićeni state i šalje na
/// Google, callback provjerava state i dozvolu, sprema enkriptirani refresh token i vraća na
/// Postavke s ishodom. Google je lažan (FakeGoogleOAuthClient), ishod određuje kod u callbacku.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class GoogleCalendarConnectTests(
    TestWebApplicationFactory factory,
    GoogleNotConfiguredFactory notConfiguredFactory) : IClassFixture<GoogleNotConfiguredFactory>
{
    private const string ConnectUrl = "/api/v1/integrations/google/connect";
    private const string CallbackUrl = "/api/v1/integrations/google/callback";

    [Fact]
    public async Task Connect_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(ConnectUrl);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Connect_LoggedIn_RedirectsToGoogleAndSetsProtectedStateCookie()
    {
        var (client, userId) = await LoggedInAsync();

        var response = await client.GetAsync(ConnectUrl);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith(FakeGoogleOAuthClient.AuthorizationEndpoint, response.Headers.Location!.ToString());
        var state = StateOf(response);

        var cookie = StateCookieHeader(response);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/v1/integrations/google", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
        // Kolačić je zaštićen (Data Protection): iz njega se ne čitaju ni korisnik ni state.
        var value = cookie.Split(';')[0][(GoogleCalendarController.StateCookieName.Length + 1)..];
        Assert.DoesNotContain(userId, value);
        Assert.DoesNotContain(state, value);
    }

    [Fact]
    public async Task Callback_Success_SavesEncryptedConnectionAndRedirectsConnected()
    {
        var (client, userId) = await LoggedInAsync();
        var code = UniqueCode();
        var before = DateTime.UtcNow;

        var response = await CallbackAsync(client, $"code={code}");

        AssertRedirectsToSettings(response, "connected");
        var connection = await ConnectionOfAsync(userId);
        Assert.NotNull(connection);
        Assert.Equal(FakeGoogleOAuthClient.EmailFor(code), connection.GoogleEmail);
        Assert.Equal(GoogleConnectionStatus.Connected, connection.Status);
        Assert.InRange(connection.ConnectedAtUtc, before.AddSeconds(-1), DateTime.UtcNow.AddSeconds(1));
        // U bazi nije čitljiv token, ali server ga može otključati (6.3).
        var refreshToken = FakeGoogleOAuthClient.RefreshTokenFor(code);
        Assert.DoesNotContain(refreshToken, connection.EncryptedRefreshToken);
        Assert.Equal(refreshToken, Protector().Unprotect(connection.EncryptedRefreshToken));
    }

    [Fact]
    public async Task Callback_Reconnect_ReplacesExistingConnection()
    {
        var (client, userId) = await LoggedInAsync();
        await CallbackAsync(client, $"code={UniqueCode()}");
        await ChangeConnectionAsync(userId, c => c.Status = GoogleConnectionStatus.NeedsReconnect);
        var secondCode = UniqueCode();

        var response = await CallbackAsync(client, $"code={secondCode}");

        AssertRedirectsToSettings(response, "connected");
        using var scope = factory.Services.CreateScope();
        var connections = await scope.ServiceProvider.GetRequiredService<AppDbContext>()
            .GoogleCalendarConnections.Where(c => c.UserId == userId).ToListAsync();
        var connection = Assert.Single(connections);
        Assert.Equal(FakeGoogleOAuthClient.EmailFor(secondCode), connection.GoogleEmail);
        Assert.Equal(GoogleConnectionStatus.Connected, connection.Status);
        Assert.Equal(FakeGoogleOAuthClient.RefreshTokenFor(secondCode), Protector().Unprotect(connection.EncryptedRefreshToken));
    }

    [Fact]
    public async Task Callback_WithoutStateCookie_RedirectsErrorAndSavesNothing()
    {
        var (client, userId) = await LoggedInAsync();

        var response = await client.GetAsync($"{CallbackUrl}?code={UniqueCode()}&state=nesto");

        AssertRedirectsToSettings(response, "error");
        Assert.False(response.Headers.Contains("Set-Cookie")); // nema kolačića, nema ni brisanja
        Assert.Null(await ConnectionOfAsync(userId));
    }

    [Fact]
    public async Task Callback_WithWrongState_RedirectsErrorAndSavesNothing()
    {
        var (client, userId) = await LoggedInAsync();
        await client.GetAsync(ConnectUrl); // postavlja pravi state u kolačić

        var response = await client.GetAsync($"{CallbackUrl}?code={UniqueCode()}&state=podmetnuti-state");

        AssertRedirectsToSettings(response, "error");
        Assert.Null(await ConnectionOfAsync(userId));
    }

    [Fact]
    public async Task Callback_AfterAnotherUserLoggedIn_RedirectsErrorAndConnectsNobody()
    {
        // Korisnik A krene povezivati, odjavi se, a u istom pregledniku se prijavi B (D56).
        var (client, firstUserId) = await LoggedInAsync();
        var state = StateOf(await client.GetAsync(ConnectUrl));
        (await client.PostAsync("/api/v1/auth/logout", null)).EnsureSuccessStatusCode();
        var secondEmail = await TestUsers.CreateAsync(factory.Services, Roles.Student);
        (await TestUsers.LoginAsync(client, secondEmail)).EnsureSuccessStatusCode();

        var response = await client.GetAsync($"{CallbackUrl}?code={UniqueCode()}&state={state}");

        AssertRedirectsToSettings(response, "error");
        Assert.Null(await ConnectionOfAsync(firstUserId));
        Assert.Null(await ConnectionOfAsync(await TestUsers.IdOfAsync(factory.Services, secondEmail)));
    }

    [Fact]
    public async Task Callback_StateIsSingleUse()
    {
        var (client, _) = await LoggedInAsync();
        var state = StateOf(await client.GetAsync(ConnectUrl));

        var first = await client.GetAsync($"{CallbackUrl}?code={UniqueCode()}&state={state}");
        var second = await client.GetAsync($"{CallbackUrl}?code={UniqueCode()}&state={state}");

        AssertRedirectsToSettings(first, "connected");
        // Prvi callback briše kolačić (istekao u prošlosti, ista putanja kao pri postavljanju).
        var deleteCookie = StateCookieHeader(first).ToLowerInvariant();
        Assert.Contains("expires=thu, 01 jan 1970", deleteCookie);
        Assert.Contains("path=/api/v1/integrations/google", deleteCookie);
        AssertRedirectsToSettings(second, "error");
    }

    [Fact]
    public async Task Callback_WhenUserDeniedAccess_RedirectsDenied()
    {
        var (client, userId) = await LoggedInAsync();

        // Ovako se Google vraća kad korisnik klikne "Odustani".
        var response = await CallbackAsync(client, "error=access_denied");

        AssertRedirectsToSettings(response, "denied");
        Assert.Null(await ConnectionOfAsync(userId));
    }

    [Fact]
    public async Task Callback_WhenCalendarScopeUnchecked_RedirectsDeniedAndSavesNothing()
    {
        var (client, userId) = await LoggedInAsync();

        var response = await CallbackAsync(client, $"code={FakeGoogleOAuthClient.NoCalendarScope}");

        AssertRedirectsToSettings(response, "denied");
        Assert.Null(await ConnectionOfAsync(userId));
    }

    [Theory]
    [InlineData("error=server_error")]                            // druga greška od Googlea
    [InlineData("")]                                              // ni koda ni greške
    [InlineData("code=" + FakeGoogleOAuthClient.InvalidCode)]     // Google odbio kod
    [InlineData("code=" + FakeGoogleOAuthClient.NoRefreshToken)]  // bez refresh tokena veza ne bi radila
    [InlineData("code=" + FakeGoogleOAuthClient.HugeRefreshToken)] // baza odbije spremanje: preusmjeravanje, ne sirovi 500
    public async Task Callback_FailedFlow_RedirectsErrorAndSavesNothing(string query)
    {
        var (client, userId) = await LoggedInAsync();

        var response = await CallbackAsync(client, query);

        AssertRedirectsToSettings(response, "error");
        Assert.Null(await ConnectionOfAsync(userId));
    }

    [Theory]
    [InlineData(FakeGoogleOAuthClient.GoogleDown)]  // zamjena koda
    [InlineData(FakeGoogleOAuthClient.EmailDown)]   // dohvat e-maila
    public async Task Callback_WhenGoogleUnavailable_RedirectsUnavailableAndSavesNothing(string code)
    {
        var (client, userId) = await LoggedInAsync();

        var response = await CallbackAsync(client, $"code={code}");

        AssertRedirectsToSettings(response, "unavailable");
        Assert.Null(await ConnectionOfAsync(userId));
    }

    [Fact]
    public async Task Callback_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync($"{CallbackUrl}?code=abc&state=nesto");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Connect_WhenGoogleNotConfigured_RedirectsUnavailableWithoutCookie()
    {
        var client = await TestUsers.LoggedInClientAsync(notConfiguredFactory);

        var response = await client.GetAsync(ConnectUrl);

        AssertRedirectsToSettings(response, "unavailable");
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Callback_WhenGoogleNotConfigured_RedirectsUnavailable()
    {
        var client = await TestUsers.LoggedInClientAsync(notConfiguredFactory);

        var response = await client.GetAsync($"{CallbackUrl}?code=abc&state=nesto");

        AssertRedirectsToSettings(response, "unavailable");
    }

    private async Task<(HttpClient Client, string UserId)> LoggedInAsync()
    {
        var client = factory.CreateApiClient();
        var email = await TestUsers.CreateAsync(factory.Services, Roles.Student);
        (await TestUsers.LoginAsync(client, email)).EnsureSuccessStatusCode();
        return (client, await TestUsers.IdOfAsync(factory.Services, email));
    }

    /// <summary>Prolazi connect pa callback s pravim state-om i dodatnim parametrima.</summary>
    private static async Task<HttpResponseMessage> CallbackAsync(HttpClient client, string query)
    {
        var state = StateOf(await client.GetAsync(ConnectUrl));
        var separator = query.Length == 0 ? "" : "&";
        return await client.GetAsync($"{CallbackUrl}?{query}{separator}state={state}");
    }

    private static string StateOf(HttpResponseMessage connectResponse) =>
        QueryHelpers.ParseQuery(connectResponse.Headers.Location!.Query)["state"].ToString();

    private static string UniqueCode() => $"ok-{Guid.NewGuid():N}";

    private static void AssertRedirectsToSettings(HttpResponseMessage response, string outcome)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal($"/app/settings?google={outcome}", response.Headers.Location?.OriginalString);
    }

    private static string StateCookieHeader(HttpResponseMessage response) =>
        response.Headers.GetValues("Set-Cookie")
            .Single(header => header.StartsWith(GoogleCalendarController.StateCookieName + "=", StringComparison.Ordinal));

    private GoogleTokenProtector Protector() => factory.Services.GetRequiredService<GoogleTokenProtector>();

    private async Task<GoogleCalendarConnection?> ConnectionOfAsync(string userId)
    {
        using var scope = factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>()
            .GoogleCalendarConnections.AsNoTracking().SingleOrDefaultAsync(c => c.UserId == userId);
    }

    private async Task ChangeConnectionAsync(string userId, Action<GoogleCalendarConnection> change)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        change(await db.GoogleCalendarConnections.SingleAsync(c => c.UserId == userId));
        await db.SaveChangesAsync();
    }
}
