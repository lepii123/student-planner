using System.Net;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Dtos.Integrations;
using StudentPlanner.Api.Integrations.GoogleCalendar;
using StudentPlanner.Api.Middleware;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Stanje Google veze i odspajanje (PLAN 11.4, D57): GET vraća stanje samo svoje veze, DELETE
/// opoziva token kod Googlea (najbolji pokušaj) i briše vezu, bez veze isto 204.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class GoogleCalendarStatusTests(
    TestWebApplicationFactory factory,
    GoogleNotConfiguredFactory notConfiguredFactory) : IClassFixture<GoogleNotConfiguredFactory>
{
    [Fact]
    public async Task Get_WithoutConnection_ReturnsNotConnected()
    {
        var (client, _) = await TestUsers.LoggedInWithIdAsync(factory);

        var response = await client.GetAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var json = await response.Content.ReadAsStringAsync();
        // Nazivi stanja kao u sources.google (9.2).
        Assert.Contains("\"status\":\"notConnected\"", json);
        Assert.Contains("\"googleEmail\":null", json);
        Assert.Contains("\"connectedAtUtc\":null", json);
        Assert.Contains("\"configured\":true", json);
    }

    [Fact]
    public async Task Get_AfterConnecting_ReturnsConnectedWithEmail()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = GoogleApi.UniqueCode();
        await GoogleApi.ConnectAsync(client, code);

        var status = await GoogleApi.GetStatusAsync(client);

        Assert.Equal(GoogleConnectionState.Connected, status.Status);
        Assert.Equal(FakeGoogleOAuthClient.EmailFor(code), status.GoogleEmail);
        var connection = await GoogleApi.ConnectionOfAsync(factory.Services, userId);
        Assert.Equal(connection!.ConnectedAtUtc, status.ConnectedAtUtc);
        Assert.Equal(DateTimeKind.Utc, status.ConnectedAtUtc!.Value.Kind);
    }

    [Fact]
    public async Task Get_WhenTokenRejected_ReturnsNeedsReconnect()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = GoogleApi.UniqueCode();
        await GoogleApi.ConnectAsync(client, code);
        await GoogleApi.ChangeConnectionAsync(
            factory.Services, userId, c => c.Status = GoogleConnectionStatus.NeedsReconnect);

        var response = await client.GetAsync(GoogleApi.Url);

        Assert.Contains("\"status\":\"needsReconnect\"", await response.Content.ReadAsStringAsync());
        var status = await GoogleApi.GetStatusAsync(client);
        Assert.Equal(FakeGoogleOAuthClient.EmailFor(code), status.GoogleEmail); // da korisnik zna koji račun
    }

    [Fact]
    public async Task Get_ShowsOnlyOwnConnection()
    {
        var (owner, _) = await TestUsers.LoggedInWithIdAsync(factory);
        await GoogleApi.ConnectAsync(owner, GoogleApi.UniqueCode());
        var (other, _) = await TestUsers.LoggedInWithIdAsync(factory);

        var status = await GoogleApi.GetStatusAsync(other);

        Assert.Equal(GoogleConnectionState.NotConnected, status.Status);
        Assert.Null(status.GoogleEmail);
    }

    [Fact]
    public async Task Get_WhenGoogleNotConfigured_ReturnsConfiguredFalse()
    {
        var client = await TestUsers.LoggedInClientAsync(notConfiguredFactory);

        var status = await GoogleApi.GetStatusAsync(client);

        Assert.Equal(GoogleConnectionState.NotConnected, status.Status);
        Assert.False(status.Configured);
    }

    [Fact]
    public async Task Get_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Delete_RevokesTokenAndDeletesConnection()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        var code = GoogleApi.UniqueCode();
        await GoogleApi.ConnectAsync(client, code);

        var response = await client.DeleteAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
        Assert.Contains(FakeGoogleOAuthClient.RefreshTokenFor(code), FakeGoogle().RevokedTokens);
        Assert.Equal(GoogleConnectionState.NotConnected, (await GoogleApi.GetStatusAsync(client)).Status);
    }

    [Fact]
    public async Task Delete_WhenRevokeFails_StillDeletesConnection()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        await GoogleApi.ConnectAsync(client, GoogleApi.UniqueCode(FakeGoogleOAuthClient.RevokeDownPrefix));

        var response = await client.DeleteAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
    }

    [Fact]
    public async Task Delete_WhenRevokeThrowsUnexpectedly_StillDeletesConnection()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        await GoogleApi.ConnectAsync(client, GoogleApi.UniqueCode(FakeGoogleOAuthClient.RevokeCrashPrefix));

        var response = await client.DeleteAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
    }

    [Fact]
    public async Task Delete_WhenGoogleNotConfigured_DeletesWithoutRevoking()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(notConfiguredFactory);
        var refreshToken = FakeGoogleOAuthClient.RefreshTokenFor(GoogleApi.UniqueCode());
        await GoogleApi.InsertConnectionAsync(notConfiguredFactory.Services, userId, refreshToken);

        var response = await client.DeleteAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await GoogleApi.ConnectionOfAsync(notConfiguredFactory.Services, userId));
        var notConfiguredGoogle = (FakeGoogleOAuthClient)notConfiguredFactory.Services.GetRequiredService<IGoogleOAuthClient>();
        Assert.DoesNotContain(refreshToken, notConfiguredGoogle.RevokedTokens);
    }

    [Fact]
    public async Task Delete_WhenTokenCannotBeDecrypted_DeletesWithoutRevoking()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        await GoogleApi.ConnectAsync(client, GoogleApi.UniqueCode());
        // Kao da su ključevi Data Protectiona izgubljeni: zapis se više ne može otključati.
        const string unreadable = "nije-zasticeno";
        await GoogleApi.ChangeConnectionAsync(factory.Services, userId, c => c.EncryptedRefreshToken = unreadable);

        var response = await client.DeleteAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
        Assert.DoesNotContain(unreadable, FakeGoogle().RevokedTokens);
    }

    [Fact]
    public async Task Delete_WithoutConnection_Returns204()
    {
        var (client, _) = await TestUsers.LoggedInWithIdAsync(factory);

        var response = await client.DeleteAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Delete_DoesNotTouchOtherUsersConnection()
    {
        var (owner, ownerId) = await TestUsers.LoggedInWithIdAsync(factory);
        var ownerCode = GoogleApi.UniqueCode();
        await GoogleApi.ConnectAsync(owner, ownerCode);
        var (other, _) = await TestUsers.LoggedInWithIdAsync(factory);

        var response = await other.DeleteAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(await GoogleApi.ConnectionOfAsync(factory.Services, ownerId));
        Assert.DoesNotContain(FakeGoogleOAuthClient.RefreshTokenFor(ownerCode), FakeGoogle().RevokedTokens);
    }

    [Fact]
    public async Task Delete_WithoutXRequestedWith_Returns400AndKeepsConnection()
    {
        var (client, userId) = await TestUsers.LoggedInWithIdAsync(factory);
        await GoogleApi.ConnectAsync(client, GoogleApi.UniqueCode());
        client.DefaultRequestHeaders.Remove(RequireXRequestedWithMiddleware.HeaderName);

        var response = await client.DeleteAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(await GoogleApi.ConnectionOfAsync(factory.Services, userId));
    }

    [Fact]
    public async Task Delete_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().DeleteAsync(GoogleApi.Url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private FakeGoogleOAuthClient FakeGoogle() =>
        (FakeGoogleOAuthClient)factory.Services.GetRequiredService<IGoogleOAuthClient>();
}
