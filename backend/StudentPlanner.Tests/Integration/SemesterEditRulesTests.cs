using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Semesters;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Uređivanje i brisanje (D31: i prošli semestri se mogu uređivati, radi unosa ranijih semestara)
/// te da se kroz zahtjev ne mogu podmetnuti polja koja postavlja server (mass assignment).
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class SemesterEditRulesTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Update_EndedSemester_IsAllowed()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var ended = await SemesterApi.CreateAsync(client, "Zimski semestar 2020./2021.", "2020-10-05", "2021-01-24");

        var response = await client.PutAsJsonAsync($"{SemesterApi.Url}/{ended.Id}",
            SemesterApi.Request("Zimski semestar 2020./2021.", "2020-10-12", "2021-01-31"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await SemesterApi.GetAsync(client, ended.Id);
        Assert.Equal(new DateOnly(2020, 10, 12), updated.StartDate);
        Assert.Equal(SemesterStatus.Ended, updated.Status);
    }

    [Fact]
    public async Task Create_IgnoresServerControlledFields()
    {
        // Mass assignment: polja koja postavlja server ne mogu se poslati u zahtjevu.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var (start, end) = SemesterApi.FutureDates(); // budući → status mora biti "upcoming"

        var response = await client.PostAsJsonAsync(SemesterApi.Url, new
        {
            name = "Budući semestar",
            startDate = start,
            endDate = end,
            status = "ended",
            userId = "neki-drugi-korisnik",
            id = 424242,
            createdAtUtc = "2000-01-01T00:00:00Z",
        });

        response.EnsureSuccessStatusCode();
        var created = (await response.Content.ReadFromJsonAsync<SemesterResponse>())!;
        Assert.Equal(SemesterStatus.Upcoming, created.Status); // iz datuma, ne iz zahtjeva
        Assert.NotEqual(424242, created.Id);
        Assert.True(created.CreatedAtUtc.Year > 2000);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{SemesterApi.Url}/{created.Id}")).StatusCode);
        Assert.Empty(await SemesterApi.ListAsync(otherClient)); // nije završio kod drugog korisnika
    }

    [Fact]
    public async Task Update_IgnoresServerControlledFields()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);

        var response = await client.PutAsJsonAsync($"{SemesterApi.Url}/{semester.Id}", new
        {
            name = "Novi naziv",
            startDate = semester.StartDate, // isti (budući) datumi → status mora ostati "upcoming"
            endDate = semester.EndDate,
            status = "ended",
            userId = "neki-drugi-korisnik",
        });

        response.EnsureSuccessStatusCode();
        var updated = await SemesterApi.GetAsync(client, semester.Id);
        Assert.Equal("Novi naziv", updated.Name);
        Assert.Equal(SemesterStatus.Upcoming, updated.Status);
    }

    [Fact]
    public async Task Delete_NonExisting_Returns404()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.DeleteAsync($"{SemesterApi.Url}/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
