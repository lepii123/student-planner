using System.Net;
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
    [Fact]
    public async Task Connect_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(GoogleApi.ConnectUrl);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Connect_LoggedIn_RedirectsToGoogleAndSetsProtectedStateCookie()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);

        var response = await client.GetAsync(GoogleApi.ConnectUrl);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith(FakeGoogleOAuthClient.AuthorizationEndpoint, response.Headers.Location!.ToString());
        var state = GoogleApi.StateOf(response);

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
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = GoogleApi.UniqueCode();
        var before = DateTime.UtcNow;

        var response = await GoogleApi.CallbackAsync(client, $"code={code}");

        AssertRedirectsToSettings(response, "connected");
        var connection = await GoogleApi.ConnectionOfAsync(factory.Services, userId);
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
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        await GoogleApi.CallbackAsync(client, $"code={GoogleApi.UniqueCode()}");
        await GoogleApi.ChangeConnectionAsync(factory.Services, userId, c => c.Status = GoogleConnectionStatus.NeedsReconnect);
        var secondCode = GoogleApi.UniqueCode();

        var response = await GoogleApi.CallbackAsync(client, $"code={secondCode}");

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
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);

        var response = await client.GetAsync($"{GoogleApi.CallbackUrl}?code={GoogleApi.UniqueCode()}&state=nesto");

        AssertRedirectsToSettings(response, "error");
        Assert.False(response.Headers.Contains("Set-Cookie")); // nema kolačića, nema ni brisanja
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
    }

    [Fact]
    public async Task Callback_WithWrongState_RedirectsErrorAndSavesNothing()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        await client.GetAsync(GoogleApi.ConnectUrl); // postavlja pravi state u kolačić

        var response = await client.GetAsync($"{GoogleApi.CallbackUrl}?code={GoogleApi.UniqueCode()}&state=podmetnuti-state");

        AssertRedirectsToSettings(response, "error");
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
    }

    [Fact]
    public async Task Callback_AfterAnotherUserLoggedIn_RedirectsErrorAndConnectsNobody()
    {
        // Korisnik A krene povezivati, odjavi se, a u istom pregledniku se prijavi B (D56).
        var (client, firstUserId) = await TestUsers.LoggedInWithIdAsync(factory);
        var state = GoogleApi.StateOf(await client.GetAsync(GoogleApi.ConnectUrl));
        (await client.PostAsync("/api/v1/auth/logout", null)).EnsureSuccessStatusCode();
        var secondEmail = await TestUsers.CreateAsync(factory.Services, Roles.Student);
        (await TestUsers.LoginAsync(client, secondEmail)).EnsureSuccessStatusCode();

        var response = await client.GetAsync($"{GoogleApi.CallbackUrl}?code={GoogleApi.UniqueCode()}&state={state}");

        AssertRedirectsToSettings(response, "error");
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, firstUserId));
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, await TestUsers.IdOfAsync(factory.Services, secondEmail)));
    }

    [Fact]
    public async Task Callback_StateIsSingleUse()
    {
        var (client, _) = await TestUsers.LoggedInWithIdAsync(factory);
        var state = GoogleApi.StateOf(await client.GetAsync(GoogleApi.ConnectUrl));

        var first = await client.GetAsync($"{GoogleApi.CallbackUrl}?code={GoogleApi.UniqueCode()}&state={state}");
        var second = await client.GetAsync($"{GoogleApi.CallbackUrl}?code={GoogleApi.UniqueCode()}&state={state}");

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
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);

        // Ovako se Google vraća kad korisnik klikne "Odustani".
        var response = await GoogleApi.CallbackAsync(client, "error=access_denied");

        AssertRedirectsToSettings(response, "denied");
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
    }

    [Fact]
    public async Task Callback_WhenCalendarScopeUnchecked_RedirectsDeniedAndSavesNothing()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);

        var response = await GoogleApi.CallbackAsync(client, $"code={FakeGoogleOAuthClient.NoCalendarScope}");

        AssertRedirectsToSettings(response, "denied");
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
    }

    [Theory]
    [InlineData("error=server_error")]                            // druga greška od Googlea
    [InlineData("")]                                              // ni koda ni greške
    [InlineData("code=" + FakeGoogleOAuthClient.InvalidCode)]     // Google odbio kod
    [InlineData("code=" + FakeGoogleOAuthClient.NoRefreshToken)]  // bez refresh tokena veza ne bi radila
    [InlineData("code=" + FakeGoogleOAuthClient.HugeRefreshToken)] // baza odbije spremanje: preusmjeravanje, ne sirovi 500
    public async Task Callback_FailedFlow_RedirectsErrorAndSavesNothing(string query)
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);

        var response = await GoogleApi.CallbackAsync(client, query);

        AssertRedirectsToSettings(response, "error");
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
    }

    [Theory]
    [InlineData(FakeGoogleOAuthClient.GoogleDown)]  // zamjena koda
    [InlineData(FakeGoogleOAuthClient.EmailDown)]   // dohvat e-maila
    public async Task Callback_WhenGoogleUnavailable_RedirectsUnavailableAndSavesNothing(string code)
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);

        var response = await GoogleApi.CallbackAsync(client, $"code={code}");

        AssertRedirectsToSettings(response, "unavailable");
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
    }

    [Fact]
    public async Task Callback_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync($"{GoogleApi.CallbackUrl}?code=abc&state=nesto");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Connect_WhenGoogleNotConfigured_RedirectsUnavailableWithoutCookie()
    {
        var client = await TestUsers.LoggedInClientAsync(notConfiguredFactory);

        var response = await client.GetAsync(GoogleApi.ConnectUrl);

        AssertRedirectsToSettings(response, "unavailable");
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Callback_WhenGoogleNotConfigured_RedirectsUnavailable()
    {
        var client = await TestUsers.LoggedInClientAsync(notConfiguredFactory);

        var response = await client.GetAsync($"{GoogleApi.CallbackUrl}?code=abc&state=nesto");

        AssertRedirectsToSettings(response, "unavailable");
    }

    private static void AssertRedirectsToSettings(HttpResponseMessage response, string outcome)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal($"/app/settings?google={outcome}", response.Headers.Location?.OriginalString);
    }

    private static string StateCookieHeader(HttpResponseMessage response) =>
        response.Headers.GetValues("Set-Cookie")
            .Single(header => header.StartsWith(GoogleCalendarController.StateCookieName + "=", StringComparison.Ordinal));

    private GoogleTokenProtector Protector() => factory.Services.GetRequiredService<GoogleTokenProtector>();
}
