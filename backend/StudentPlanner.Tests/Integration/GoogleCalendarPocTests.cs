using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using StudentPlanner.Api.Controllers;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Google PoC (PLAN Faza 2.5): preusmjeravanje na Google i provjera OAuth state-a u callbacku.
/// Zamjena koda za token i dohvat događaja traže pravi Google, pa se provjeravaju ručno.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class GoogleCalendarPocTests(
    TestWebApplicationFactory factory,
    GoogleNotConfiguredFactory notConfiguredFactory) : IClassFixture<GoogleNotConfiguredFactory>
{
    private const string ConnectUrl = "/api/v1/integrations/google/connect";
    private const string CallbackUrl = "/api/v1/integrations/google/callback";
    private const string InvalidStateDetail = "Invalid or missing OAuth state.";

    [Fact]
    public async Task Connect_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(ConnectUrl);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Connect_LoggedIn_RedirectsToGoogleWithReadOnlyScopeAndState()
    {
        var client = await LoggedInClientAsync(factory);

        var response = await client.GetAsync(ConnectUrl);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = response.Headers.Location!;
        Assert.Equal("accounts.google.com", location.Host);

        var query = QueryHelpers.ParseQuery(location.Query);
        Assert.Equal(TestGoogle.ClientId, query["client_id"]);
        Assert.Equal(TestGoogle.RedirectUri, query["redirect_uri"]);
        Assert.Equal("code", query["response_type"]);
        Assert.Equal("https://www.googleapis.com/auth/calendar.readonly", query["scope"]); // samo čitanje (11.2)
        // Refresh token se traži i uvijek izdaje (prompt=consent), vidi GoogleCalendarPocService.
        Assert.Equal("offline", query["access_type"]);
        Assert.Equal("consent", query["prompt"]);

        // Isti state ide Googleu i u HttpOnly kolačić, da ga callback može usporediti.
        var stateCookie = StateCookie(response);
        Assert.Contains($"{GoogleCalendarPocController.StateCookieName}={query["state"]}", stateCookie);
        Assert.Contains("httponly", stateCookie, StringComparison.OrdinalIgnoreCase);
    }

    // Testovi callbacka šalju code=abc. Provjera POSEBNE poruke dokazuje da je zahtjev zaustavila
    // provjera state-a — inače bi otišao Googleu (koji bi s lažnim klijentom također dao 400).

    [Fact]
    public async Task Callback_WithoutStateCookie_Returns400InvalidState()
    {
        var client = await LoggedInClientAsync(factory);

        var response = await client.GetAsync($"{CallbackUrl}?code=abc&state=nesto");

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, InvalidStateDetail);
    }

    [Fact]
    public async Task Callback_WithWrongState_Returns400InvalidState()
    {
        var client = await LoggedInClientAsync(factory);
        await client.GetAsync(ConnectUrl); // postavlja pravi state u kolačić

        var response = await client.GetAsync($"{CallbackUrl}?code=abc&state=podmetnuti-state");

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, InvalidStateDetail);
    }

    [Fact]
    public async Task Callback_WhenUserDeniedAccess_Returns400NotGranted()
    {
        var client = await LoggedInClientAsync(factory);
        var state = await ConnectAndGetStateAsync(client);

        // Ovako se Google vraća kad korisnik klikne "Odustani".
        var response = await client.GetAsync($"{CallbackUrl}?error=access_denied&state={state}");

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Google authorization was not granted.");
    }

    [Fact]
    public async Task Callback_StateIsSingleUse()
    {
        var client = await LoggedInClientAsync(factory);
        var state = await ConnectAndGetStateAsync(client);

        var first = await client.GetAsync($"{CallbackUrl}?error=access_denied&state={state}");
        // Isti state drugi put više ne prolazi provjeru.
        var second = await client.GetAsync($"{CallbackUrl}?code=abc&state={state}");

        // Prvi callback briše kolačić (istekao u prošlosti, ista putanja kao pri postavljanju).
        var deleteCookie = StateCookie(first).ToLowerInvariant();
        Assert.Contains("expires=thu, 01 jan 1970", deleteCookie);
        Assert.Contains("path=/api/v1/integrations/google", deleteCookie);
        await AssertProblemAsync(second, HttpStatusCode.BadRequest, InvalidStateDetail);
    }

    [Fact]
    public async Task Callback_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync($"{CallbackUrl}?code=abc&state=nesto");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Callback_WhenGoogleNotConfigured_Returns503()
    {
        var client = await LoggedInClientAsync(notConfiguredFactory);

        var response = await client.GetAsync($"{CallbackUrl}?code=abc&state=nesto");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Connect_WhenGoogleNotConfigured_Returns503()
    {
        var client = await LoggedInClientAsync(notConfiguredFactory);

        var response = await client.GetAsync(ConnectUrl);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private static async Task<HttpClient> LoggedInClientAsync(ApiFactoryBase api)
    {
        var client = api.CreateApiClient();
        var email = await TestUsers.CreateAsync(api.Services, Roles.Student);
        (await TestUsers.LoginAsync(client, email)).EnsureSuccessStatusCode();
        return client;
    }

    private static async Task<string> ConnectAndGetStateAsync(HttpClient client)
    {
        var connect = await client.GetAsync(ConnectUrl);
        return QueryHelpers.ParseQuery(connect.Headers.Location!.Query)["state"].ToString();
    }

    private static async Task AssertProblemAsync(
        HttpResponseMessage response, HttpStatusCode expectedStatus, string expectedDetail)
    {
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(expectedDetail, problem?.Detail);
    }

    private static string StateCookie(HttpResponseMessage response) =>
        response.Headers.GetValues("Set-Cookie")
            .Single(header => header.StartsWith(GoogleCalendarPocController.StateCookieName + "=", StringComparison.Ordinal));
}
