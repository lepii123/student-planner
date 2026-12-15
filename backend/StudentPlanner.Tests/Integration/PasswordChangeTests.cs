using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Auth;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// PUT /api/v1/auth/me/password (D65): trenutna lozinka mora biti točna, nova po pravilima (PLAN 10.1);
/// nakon promjene trenutna sesija je odjavljena, a ostale prestaju vrijediti (security stamp).
/// Testovi ostalih sesija rade na API-ju koji kolačić provjerava pri svakom zahtjevu.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class PasswordChangeTests(
    TestWebApplicationFactory factory,
    ImmediateSessionCheckFactory immediate) : IClassFixture<ImmediateSessionCheckFactory>
{
    private const string Url = "/api/v1/auth/me/password";
    private const string NewPassword = "novalozinka7";

    [Fact]
    public async Task Change_Returns204_LogsOut_AndOnlyNewPasswordWorks()
    {
        var (client, email) = await LoggedInAsync(factory);

        var response = await client.PutAsJsonAsync(Url, new ChangePasswordRequest(TestUsers.Password, NewPassword));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsByteArrayAsync());
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/auth/me")).StatusCode);
        var fresh = factory.CreateApiClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await TestUsers.LoginAsync(fresh, email)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await TestUsers.LoginAsync(fresh, email, NewPassword)).StatusCode);
    }

    [Fact]
    public async Task Change_EndsOtherSessions()
    {
        var (client, email) = await LoggedInAsync(immediate);
        var otherBrowser = immediate.CreateApiClient();
        (await TestUsers.LoginAsync(otherBrowser, email)).EnsureSuccessStatusCode();

        (await client.PutAsJsonAsync(Url, new ChangePasswordRequest(TestUsers.Password, NewPassword)))
            .EnsureSuccessStatusCode();

        Assert.Equal(HttpStatusCode.Unauthorized, (await otherBrowser.GetAsync("/api/v1/auth/me")).StatusCode);
    }

    [Fact]
    public async Task WrongCurrentPassword_Returns400_AndPasswordUnchanged()
    {
        var (client, email) = await LoggedInAsync(factory);

        var response = await client.PutAsJsonAsync(Url, new ChangePasswordRequest("krivalozinka1", NewPassword));

        Assert.Equal(["CurrentPassword"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await TestUsers.LoginAsync(factory.CreateApiClient(), email)).StatusCode);
    }

    [Theory]
    [InlineData("kratko1")]      // kraće od 8 znakova
    [InlineData("samoslova")]    // bez brojke
    [InlineData("12345678")]     // bez slova
    [InlineData(TestUsers.Password)] // ista kao trenutna
    public async Task InvalidNewPassword_Returns400OnNewPassword(string newPassword)
    {
        var (client, _) = await LoggedInAsync(factory);

        var response = await client.PutAsJsonAsync(Url, new ChangePasswordRequest(TestUsers.Password, newPassword));

        Assert.Equal(["NewPassword"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/auth/me")).StatusCode);
    }

    [Fact]
    public async Task MissingFields_Returns400()
    {
        var (client, _) = await LoggedInAsync(factory);

        var response = await client.PutAsJsonAsync(Url, new { });

        var errors = await ProblemAssert.ValidationErrorsAsync(response);
        Assert.Contains("CurrentPassword", errors.Keys);
        Assert.Contains("NewPassword", errors.Keys);
    }

    [Fact]
    public async Task SamePassword_ReturnsSamePasswordMessage()
    {
        var (client, _) = await LoggedInAsync(factory);

        var response = await client.PutAsJsonAsync(Url, new ChangePasswordRequest(TestUsers.Password, TestUsers.Password));

        var errors = await ProblemAssert.ValidationErrorsAsync(response);
        Assert.Equal([AuthService.SamePasswordMessage], errors["NewPassword"]);
    }

    [Fact]
    public async Task WhenUserWasDeleted_Returns401()
    {
        var (client, email) = await LoggedInAsync(factory);
        await TestUsers.ChangeAsync(factory.Services, email, (userManager, user) => userManager.DeleteAsync(user));

        var response = await client.PutAsJsonAsync(Url, new ChangePasswordRequest(TestUsers.Password, NewPassword));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient()
            .PutAsJsonAsync(Url, new ChangePasswordRequest(TestUsers.Password, NewPassword));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task<(HttpClient Client, string Email)> LoggedInAsync(ApiFactoryBase api)
    {
        var client = api.CreateApiClient();
        var email = await TestUsers.CreateAsync(api.Services, Roles.Student);
        (await TestUsers.LoginAsync(client, email)).EnsureSuccessStatusCode();
        return (client, email);
    }
}
