using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Semesters;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Vlasništvo (PLAN 10.4, D8): student B ne može pročitati, izmijeniti ni obrisati semestar
/// studenta A — dobiva 404, kao da semestar ne postoji. A-ov semestar ostaje netaknut.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class SemesterOwnershipTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task OtherUser_GetsNotFoundOnEveryEndpoint_AndCannotChangeAnything()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(ownerClient);
        var url = $"{SemesterApi.Url}/{semester.Id}";

        var responses = new[]
        {
            await otherClient.GetAsync(url),
            await otherClient.PutAsJsonAsync(url, SemesterApi.Request("Preuzeto", "2030-10-07", "2031-01-26")),
            await otherClient.DeleteAsync(url),
        };

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        var unchanged = await SemesterApi.GetAsync(ownerClient, semester.Id);
        Assert.Equal(semester.Name, unchanged.Name);
        Assert.Equal(semester.StartDate, unchanged.StartDate);
    }

    [Fact]
    public async Task List_ShowsOnlyOwnSemesters()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        await SemesterApi.CreateAsync(ownerClient);
        var own = await SemesterApi.CreateAsync(otherClient, "Moj semestar", "2026-10-05", "2027-01-24");

        var list = await SemesterApi.ListAsync(otherClient);

        Assert.Equal([own.Id], list.Select(s => s.Id));
    }

    [Fact]
    public async Task Current_NeverReturnsOtherUsersSemester()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        await SemesterApi.CreateAsync(ownerClient);

        var response = await otherClient.GetAsync($"{SemesterApi.Url}/current");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task OtherUsersSemester_IsNotAnOverlap()
    {
        // Preklapanje se provjerava samo među semestrima istog korisnika.
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var owners = await SemesterApi.CreateAsync(ownerClient);

        var mine = await otherClient.PostAsJsonAsync(SemesterApi.Url,
            new SaveSemesterRequest("Isti datumi", owners.StartDate, owners.EndDate));

        Assert.Equal(HttpStatusCode.Created, mine.StatusCode);
        Assert.NotNull(await mine.Content.ReadFromJsonAsync<SemesterResponse>());
    }
}
