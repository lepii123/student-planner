using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Auth;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>PUT /api/v1/auth/me: promjena imena i vremenske zone (PLAN 9.2, D61).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class ProfileEndpointsTests(TestWebApplicationFactory factory)
{
    private const string Url = "/api/v1/auth/me";

    [Fact]
    public async Task UpdateMe_WithValidData_Returns200AndGetMeShowsChange()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PutAsJsonAsync(Url, new UpdateProfileRequest("  Ana Anić  ", "America/New_York"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<MeResponse>();
        Assert.Equal(("Ana Anić", "America/New_York"), (updated!.DisplayName, updated.TimeZoneId));
        var me = await client.GetFromJsonAsync<MeResponse>(Url);
        Assert.Equal(("Ana Anić", "America/New_York"), (me!.DisplayName, me.TimeZoneId));
        Assert.Equal(updated, me);
    }

    [Fact]
    public async Task UpdateMe_DoesNotEndSession()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        (await client.PutAsJsonAsync(Url, new UpdateProfileRequest("Ana", "Europe/London"))).EnsureSuccessStatusCode();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/semesters")).StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task UpdateMe_WithoutName_Returns400WithDisplayNameError(string? displayName)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PutAsJsonAsync(Url, new UpdateProfileRequest(displayName!, "Europe/Zagreb"));

        var errors = await ProblemAssert.ValidationErrorsAsync(response);
        Assert.Contains("DisplayName", errors.Keys);
    }

    [Fact]
    public async Task UpdateMe_WithTooLongName_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PutAsJsonAsync(Url, new UpdateProfileRequest(new string('a', 101), "Europe/Zagreb"));

        var errors = await ProblemAssert.ValidationErrorsAsync(response);
        Assert.Contains("DisplayName", errors.Keys);
    }

    [Theory]
    [InlineData("Mars/Olympus_Mons")]
    [InlineData("Central Europe Standard Time")]
    [InlineData("")]
    public async Task UpdateMe_WithInvalidTimeZone_Returns400AndKeepsProfile(string timeZoneId)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var before = await client.GetFromJsonAsync<MeResponse>(Url);

        var response = await client.PutAsJsonAsync(Url, new UpdateProfileRequest("Novo ime", timeZoneId));

        var errors = await ProblemAssert.ValidationErrorsAsync(response);
        Assert.Equal(["TimeZoneId"], errors.Keys);
        Assert.Equal(before, await client.GetFromJsonAsync<MeResponse>(Url));
    }

    [Fact]
    public async Task UpdateMe_Anonymous_Returns401()
    {
        var response = await factory.CreateApiClient()
            .PutAsJsonAsync(Url, new UpdateProfileRequest("Ana", "Europe/Zagreb"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateMe_ChangesTodayForDeadlines()
    {
        // UTC+14 i UTC−11 su uvijek barem dan razmaka: rok "danas" u Pago Pagu u Kiritimatiju je već prošao.
        // Jedini mogući pad: ponoć u Pago Pagu točno između računanja datuma i prvog GET-a (milisekunde).
        var client = await TestUsers.LoggedInClientAsync(factory);
        var behind = TimeZoneInfo.FindSystemTimeZoneById("Pacific/Pago_Pago");
        var todayBehind = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, behind).DateTime);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(dueDate: todayBehind));

        await SetZoneAsync(client, "Pacific/Pago_Pago");
        Assert.False((await TaskApi.GetAsync(client, task.Id)).IsOverdue);

        await SetZoneAsync(client, "Pacific/Kiritimati");
        Assert.True((await TaskApi.GetAsync(client, task.Id)).IsOverdue);
    }

    [Fact]
    public async Task Me_WhenUserWasDeleted_Returns401ForGetAndPut()
    {
        var client = factory.CreateApiClient();
        var email = await TestUsers.CreateAsync(factory.Services, Roles.Student);
        (await TestUsers.LoginAsync(client, email)).EnsureSuccessStatusCode();
        await TestUsers.ChangeAsync(factory.Services, email, (userManager, user) => userManager.DeleteAsync(user));

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Url)).StatusCode);
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            (await client.PutAsJsonAsync(Url, new UpdateProfileRequest("Ana", "Europe/Zagreb"))).StatusCode);
    }

    [Fact]
    public async Task UpdateMe_ConcurrentRequests_NeverReturn500()
    {
        // Istovremena spremanja mogu dobiti zastarjeli ConcurrencyStamp: takav odgovor je 409, nikad 500.
        var client = await TestUsers.LoggedInClientAsync(factory);

        var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(i =>
            client.PutAsJsonAsync(Url, new UpdateProfileRequest($"Ana {i}", "Europe/Zagreb"))));

        Assert.All(responses, response =>
            Assert.Contains(response.StatusCode, new[] { HttpStatusCode.OK, HttpStatusCode.Conflict }));
        Assert.Contains(responses, response => response.StatusCode == HttpStatusCode.OK);
    }

    private static async Task SetZoneAsync(HttpClient client, string timeZoneId) =>
        (await client.PutAsJsonAsync(Url, new UpdateProfileRequest("Ana", timeZoneId))).EnsureSuccessStatusCode();
}
