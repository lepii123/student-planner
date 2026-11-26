using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Semesters;

namespace StudentPlanner.Tests.Integration;

/// <summary>/api/v1/semesters: CRUD i validacija (PLAN 9.2, 8.1).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class SemesterEndpointsTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Create_Returns201WithLocationAndData()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(SemesterApi.Url,
            SemesterApi.Request("  Zimski 2026./2027. ", "2026-10-05", "2027-01-24"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var semester = await response.Content.ReadFromJsonAsync<SemesterResponse>();
        Assert.NotNull(semester);
        Assert.Equal($"{SemesterApi.Url}/{semester.Id}", response.Headers.Location?.AbsolutePath);
        Assert.Equal("Zimski 2026./2027.", semester.Name); // obrezano
        Assert.Equal(new DateOnly(2026, 10, 5), semester.StartDate);
        Assert.Equal(new DateOnly(2027, 1, 24), semester.EndDate);
    }

    [Fact]
    public async Task Get_ReturnsTimestampsAsUtcWithZ()
    {
        // D27: trenuci iz baze moraju izaći kao UTC ("…Z"), inače ih frontend tumači kao lokalne.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var created = await SemesterApi.CreateAsync(client);

        var json = await client.GetStringAsync($"{SemesterApi.Url}/{created.Id}");
        var semester = await SemesterApi.GetAsync(client, created.Id);

        Assert.Matches("\"createdAtUtc\":\"[^\"]+Z\"", json);
        Assert.Equal(DateTimeKind.Utc, semester.CreatedAtUtc.Kind);
        Assert.InRange(semester.CreatedAtUtc, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(1));
    }

    [Fact]
    public async Task List_ReturnsAllSemesters_NewestStartFirst()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var winter = await SemesterApi.CreateAsync(client, "Zimski", "2026-10-05", "2027-01-24");
        var summer = await SemesterApi.CreateAsync(client, "Ljetni", "2027-03-01", "2027-06-20");
        var old = await SemesterApi.CreateAsync(client, "Stari", "2020-10-05", "2021-01-24");

        var list = await SemesterApi.ListAsync(client);

        Assert.Equal([summer.Id, winter.Id, old.Id], list.Select(s => s.Id));
    }

    [Fact]
    public async Task Status_IsSentAsReadableText()
    {
        // D33: enum u JSON-u je tekst ("upcoming"), ne broj.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var created = await SemesterApi.CreateAsync(client);

        var json = await client.GetStringAsync($"{SemesterApi.Url}/{created.Id}");

        Assert.Contains("\"status\":\"upcoming\"", json);
    }

    [Fact]
    public async Task Update_ChangesNameAndDates()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var created = await SemesterApi.CreateAsync(client);

        var response = await client.PutAsJsonAsync($"{SemesterApi.Url}/{created.Id}",
            SemesterApi.Request("Zimski (izmijenjen)", "2030-09-30", "2031-01-19"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await SemesterApi.GetAsync(client, created.Id);
        Assert.Equal("Zimski (izmijenjen)", updated.Name);
        Assert.Equal(new DateOnly(2030, 9, 30), updated.StartDate);
        Assert.True(updated.UpdatedAtUtc >= created.UpdatedAtUtc);
    }

    [Fact]
    public async Task Delete_Returns204_ThenGetReturns404()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var created = await SemesterApi.CreateAsync(client);

        var delete = await client.DeleteAsync($"{SemesterApi.Url}/{created.Id}");
        var get = await client.GetAsync($"{SemesterApi.Url}/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Theory]
    [InlineData("2027-02-28", "2026-10-01")] // kraj prije početka
    [InlineData("2026-10-01", "2026-10-01")] // isti dan
    public async Task Create_EndNotAfterStart_Returns400WithEndDateError(string start, string end)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(SemesterApi.Url, SemesterApi.Request("Zimski", start, end));

        Assert.Equal(["EndDate"], (await ValidationErrorsAsync(response)).Keys);
    }

    [Theory]
    [InlineData("2026-11-03", "2026-11-23")] // 3 tjedna (primjer iz ručnog testa)
    [InlineData("2026-10-05", "2026-12-26")] // 83 dana — dan manje od 12 tjedana
    [InlineData("2026-10-05", "2027-02-08")] // 127 dana — dan više od 18 tjedana
    public async Task Create_DurationOutside12To18Weeks_Returns400WithEndDateError(string start, string end)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(SemesterApi.Url, SemesterApi.Request("Zimski", start, end));

        Assert.Equal(["EndDate"], (await ValidationErrorsAsync(response)).Keys);
    }

    [Theory]
    [InlineData("2026-10-05", "2026-12-27")] // točno 12 tjedana (84 dana)
    [InlineData("2026-10-05", "2027-01-24")] // uobičajenih 16 tjedana
    [InlineData("2026-10-05", "2027-02-07")] // točno 18 tjedana (126 dana)
    public async Task Create_DurationWithin12To18Weeks_Returns201(string start, string end)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(SemesterApi.Url, SemesterApi.Request("Zimski", start, end));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutNameAndDates_Returns400ForEachField()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(SemesterApi.Url, new { name = "" });

        var errors = await ValidationErrorsAsync(response);
        Assert.Equal(["EndDate", "Name", "StartDate"], errors.Keys.Order());
    }

    [Fact]
    public async Task Update_EndNotAfterStart_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var created = await SemesterApi.CreateAsync(client);

        var response = await client.PutAsJsonAsync($"{SemesterApi.Url}/{created.Id}",
            SemesterApi.Request("Zimski", "2027-02-28", "2026-10-01"));

        Assert.Equal(["EndDate"], (await ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Get_NonExisting_Returns404()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.GetAsync($"{SemesterApi.Url}/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task List_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(SemesterApi.Url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task<IDictionary<string, string[]>> ValidationErrorsAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        return problem!.Errors;
    }
}
