using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Events;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Vlasništvo događaja (PLAN 10.4, 8.4): student B ne vidi i ne mijenja događaje studenta A (404),
/// ne može vezati događaj uz A-ov kolegij (400 uz CourseId), a vlasnik se ne može podmetnuti.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class EventOwnershipTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task OtherUser_GetsNotFoundOnEveryEndpoint_AndCannotChangeAnything()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var created = await EventApi.CreateAsync(ownerClient);
        var before = await EventApi.GetAsync(ownerClient, created.Id);
        var url = $"{EventApi.Url}/{created.Id}";

        var responses = new[]
        {
            await otherClient.GetAsync(url),
            await otherClient.PutAsJsonAsync(url, EventApi.Request("Preuzeto")),
            await otherClient.DeleteAsync(url),
        };

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal(before, await EventApi.GetAsync(ownerClient, created.Id));
    }

    [Fact]
    public async Task CannotUseOtherUsersCourse_OnCreateOrUpdate()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var ownerCourseId = await ScheduleApi.NewCourseAsync(ownerClient);
        var otherEvent = await EventApi.CreateAsync(otherClient);

        var create = await otherClient.PostAsJsonAsync(EventApi.Url, EventApi.Request(courseId: ownerCourseId));
        var update = await otherClient.PutAsJsonAsync(
            $"{EventApi.Url}/{otherEvent.Id}", EventApi.Request(courseId: ownerCourseId));

        Assert.Equal(["CourseId"], (await ProblemAssert.ValidationErrorsAsync(create)).Keys);
        Assert.Equal(["CourseId"], (await ProblemAssert.ValidationErrorsAsync(update)).Keys);
        Assert.Null((await EventApi.GetAsync(otherClient, otherEvent.Id)).CourseId);
    }

    [Fact]
    public async Task NonExistingCourse_Returns400OnCourseId()
    {
        // Nepostojeći kolegij izgleda isto kao tuđi (ne otkriva se što postoji, D42).
        var client = await TestUsers.LoggedInClientAsync(factory);
        var created = await EventApi.CreateAsync(client);

        var create = await client.PostAsJsonAsync(EventApi.Url, EventApi.Request(courseId: 999999));
        var update = await client.PutAsJsonAsync($"{EventApi.Url}/{created.Id}", EventApi.Request(courseId: 999999));

        Assert.Equal(["CourseId"], (await ProblemAssert.ValidationErrorsAsync(create)).Keys);
        Assert.Equal(["CourseId"], (await ProblemAssert.ValidationErrorsAsync(update)).Keys);
    }

    [Fact]
    public async Task Create_IgnoresServerControlledFields()
    {
        // DTO ta polja nema, pa se tiho preskaču (mass assignment ne prolazi).
        var client = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var requestedAt = DateTime.UtcNow;

        var response = await client.PostAsJsonAsync(EventApi.Url, new
        {
            title = "Trening",
            category = "sportHealth",
            startAtUtc = "2026-12-15T17:00:00Z",
            endAtUtc = "2026-12-15T18:00:00Z",
            userId = "neki-drugi-korisnik",
            id = 424242,
            createdAtUtc = "2020-01-01T00:00:00Z",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<EventResponse>())!;
        Assert.NotEqual(424242, created.Id);
        // Vrijeme stvaranja postavlja server (sada), ne tijelo zahtjeva.
        Assert.InRange(created.CreatedAtUtc, requestedAt.AddMinutes(-1), DateTime.UtcNow.AddMinutes(1));
        Assert.Equal(HttpStatusCode.NotFound, (await otherClient.GetAsync($"{EventApi.Url}/{created.Id}")).StatusCode);
        Assert.Equal("Trening", (await EventApi.GetAsync(client, created.Id)).Title);
    }
}
