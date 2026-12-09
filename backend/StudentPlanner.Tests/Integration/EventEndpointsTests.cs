using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Events;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>/api/v1/events: CRUD, oblik JSON-a, vrijeme u UTC-u i validacija (PLAN 8.1, 9.2, D42).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class EventEndpointsTests(TestWebApplicationFactory factory)
{
    private static DateTime Utc(int day, int hour, int minute = 0, int second = 0) =>
        new(2026, 12, day, hour, minute, second, DateTimeKind.Utc);

    [Fact]
    public async Task Create_Returns201WithLocationAndData()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);

        var response = await client.PostAsJsonAsync(EventApi.Url, EventApi.Request(
            "  Konzultacije ", EventCategory.University, Utc(15, 10, 0, 42), Utc(15, 11, 0, 59), courseId,
            " Pitanja za seminar ", " Ured 12 "));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<EventResponse>())!;
        Assert.Equal($"{EventApi.Url}/{created.Id}", response.Headers.Location?.AbsolutePath);
        Assert.Equal("Konzultacije", created.Title);                       // obrezano
        Assert.Equal("Pitanja za seminar", created.Description);
        Assert.Equal("Ured 12", created.Location);
        Assert.Equal(EventCategory.University, created.Category);
        Assert.Equal(Utc(15, 10), created.StartAtUtc);                     // sekunde odbačene
        Assert.Equal(Utc(15, 11), created.EndAtUtc);
        Assert.Equal(courseId, created.CourseId);
        Assert.Equal("Baze podataka", created.CourseName);
        Assert.Equal("#6C5DD3", created.CourseColor);
        // Iz baze isto (vremena stvaranja usporedi Update_ChangesAllFields: MySQL ih čuva na mikrosekundu).
        var fetched = await EventApi.GetAsync(client, created.Id);
        Assert.Equal(created with { CreatedAtUtc = fetched.CreatedAtUtc, UpdatedAtUtc = fetched.UpdatedAtUtc }, fetched);
    }

    [Fact]
    public async Task Json_UsesReadableCategoryAndUtcTimes()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var created = await EventApi.CreateAsync(client);

        var json = await client.GetStringAsync($"{EventApi.Url}/{created.Id}");

        Assert.Contains("\"category\":\"sportHealth\"", json);
        Assert.Contains("\"startAtUtc\":\"2026-12-15T17:00:00Z\"", json);
        Assert.Contains("\"endAtUtc\":\"2026-12-15T18:30:00Z\"", json);
    }

    [Fact]
    public async Task Create_WithOffset_IsStoredInUtc()
    {
        // 18:00 po zagrebačkom zimskom vremenu (+01:00) = 17:00 UTC.
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(EventApi.Url, new
        {
            title = "Trening",
            category = "sportHealth",
            startAtUtc = "2026-12-15T18:00:00+01:00",
            endAtUtc = "2026-12-15T19:30:00+01:00",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<EventResponse>())!;
        Assert.Equal(Utc(15, 17), created.StartAtUtc);
        Assert.Equal(Utc(15, 18, 30), created.EndAtUtc);
    }

    [Fact]
    public async Task Create_WithoutTimeZone_Returns400OnBothTimes()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(EventApi.Url, new
        {
            title = "Trening",
            category = "sportHealth",
            startAtUtc = "2026-12-15T18:00:00",
            endAtUtc = "2026-12-15T19:30:00",
        });

        Assert.Equal(["EndAtUtc", "StartAtUtc"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys.Order());
    }

    [Fact]
    public async Task Create_MissingFields_Returns400ForEach()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(EventApi.Url, new { description = "Bez ičega" });

        Assert.Equal(["Category", "EndAtUtc", "StartAtUtc", "Title"],
            (await ProblemAssert.ValidationErrorsAsync(response)).Keys.Order());
    }

    [Fact]
    public async Task Create_InvalidValues_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var tooLong = await client.PostAsJsonAsync(EventApi.Url, EventApi.Request(
            new string('a', 201), description: new string('b', 2001), location: new string('c', 101)));
        var unknownCategory = await client.PostAsJsonAsync(EventApi.Url, new
        {
            title = "Trening",
            category = 42,
            startAtUtc = "2026-12-15T17:00:00Z",
            endAtUtc = "2026-12-15T18:00:00Z",
        });

        Assert.Equal(["Description", "Location", "Title"],
            (await ProblemAssert.ValidationErrorsAsync(tooLong)).Keys.Order());
        Assert.Equal(["Category"], (await ProblemAssert.ValidationErrorsAsync(unknownCategory)).Keys);
    }

    [Fact]
    public async Task Create_NonExistingCourseAndTimeWithoutZone_ReturnsAllErrors()
    {
        // Servis skuplja sve greške odjednom (vrijeme i kolegij), kao kod zadataka.
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(EventApi.Url, new
        {
            title = "Trening",
            category = "sportHealth",
            startAtUtc = "2026-12-15T18:00:00",
            endAtUtc = "2026-12-15T19:30:00",
            courseId = 999999,
        });

        Assert.Equal(["CourseId", "EndAtUtc", "StartAtUtc"],
            (await ProblemAssert.ValidationErrorsAsync(response)).Keys.Order());
    }

    [Theory]
    [InlineData(15, 18, 15, 18)]   // kraj = početak
    [InlineData(15, 18, 15, 17)]   // kraj prije početka
    [InlineData(1, 8, 15, 9)]      // 14 dana i 1 sat
    public async Task Create_InvalidRange_Returns400OnEnd(int startDay, int startHour, int endDay, int endHour)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(EventApi.Url,
            EventApi.Request(start: Utc(startDay, startHour), end: Utc(endDay, endHour)));

        Assert.Equal(["EndAtUtc"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Create_EmptyOptionalTexts_AreStoredAsNull()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var created = await EventApi.CreateAsync(client, EventApi.Request(description: "   ", location: ""));

        Assert.Null(created.Description);
        Assert.Null(created.Location);
        Assert.Null(created.CourseId);
    }

    [Fact]
    public async Task Update_ChangesAllFields()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var created = await EventApi.CreateAsync(client, EventApi.Request(courseId: courseId, location: "Dvorana"));
        var before = await EventApi.GetAsync(client, created.Id);     // vremena kako su u bazi

        var response = await client.PutAsJsonAsync($"{EventApi.Url}/{created.Id}", EventApi.Request(
            "Posao u kafiću", EventCategory.Work, Utc(20, 22), Utc(21, 2)));

        response.EnsureSuccessStatusCode();
        var updated = await EventApi.GetAsync(client, created.Id);
        Assert.Equal("Posao u kafiću", updated.Title);
        Assert.Equal(EventCategory.Work, updated.Category);
        Assert.Equal(Utc(20, 22), updated.StartAtUtc);
        Assert.Equal(Utc(21, 2), updated.EndAtUtc);                     // preko ponoći
        Assert.Null(updated.CourseId);
        Assert.Null(updated.Location);
        Assert.Equal(before.CreatedAtUtc, updated.CreatedAtUtc);
        Assert.True(updated.UpdatedAtUtc >= before.UpdatedAtUtc);
    }

    [Fact]
    public async Task Update_InvalidRange_Returns400AndKeepsEvent()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var created = await EventApi.CreateAsync(client);
        var before = await EventApi.GetAsync(client, created.Id);

        var response = await client.PutAsJsonAsync($"{EventApi.Url}/{created.Id}",
            EventApi.Request(start: Utc(15, 18), end: Utc(15, 17)));

        Assert.Equal(["EndAtUtc"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
        Assert.Equal(before, await EventApi.GetAsync(client, created.Id));
    }

    [Fact]
    public async Task Delete_Returns204_ThenNotFound()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var created = await EventApi.CreateAsync(client);
        var url = $"{EventApi.Url}/{created.Id}";

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Missing_Returns404ProblemDetails()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var get = await client.GetAsync($"{EventApi.Url}/999999999");
        var put = await client.PutAsJsonAsync($"{EventApi.Url}/999999999", EventApi.Request());

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal("application/problem+json", get.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }

    [Fact]
    public async Task WithoutLogin_Returns401()
    {
        var client = factory.CreateApiClient();

        var responses = new[]
        {
            await client.PostAsJsonAsync(EventApi.Url, EventApi.Request()),
            await client.GetAsync($"{EventApi.Url}/1"),
            await client.PutAsJsonAsync($"{EventApi.Url}/1", EventApi.Request()),
            await client.DeleteAsync($"{EventApi.Url}/1"),
        };

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode));
    }
}
