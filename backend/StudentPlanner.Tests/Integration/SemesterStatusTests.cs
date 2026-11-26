using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Semesters;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Status iz datuma, "trenutni semestar" i zabrana preklapanja (PLAN 7.6, D32).
/// Tekući semestar se pravi oko današnjeg dana (SemesterApi.CurrentDates), pa testovi ne ovise o datumu.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class SemesterStatusTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Status_ComputedFromDates()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var (start, end) = SemesterApi.CurrentDates();

        var ended = await SemesterApi.CreateAsync(client, "Prošli", "2020-10-05", "2021-01-24");
        var current = await SemesterApi.CreateAsync(client, "Tekući", start, end);
        var upcoming = await SemesterApi.CreateAsync(client, "Budući"); // 2 godine od danas

        Assert.Equal(SemesterStatus.Ended, ended.Status);
        Assert.Equal(SemesterStatus.Current, current.Status);
        Assert.Equal(SemesterStatus.Upcoming, upcoming.Status);
    }

    [Fact]
    public async Task Current_IsTheOngoingSemester()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var (start, end) = SemesterApi.CurrentDates();
        await SemesterApi.CreateAsync(client, "Prošli", "2020-10-05", "2021-01-24");
        var ongoing = await SemesterApi.CreateAsync(client, "Tekući", start, end);
        await SemesterApi.CreateAsync(client, "Budući"); // 2 godine od danas

        Assert.Equal(ongoing.Id, (await CurrentAsync(client)).Id);
    }

    [Fact]
    public async Task Current_WithoutOngoing_IsNearestUpcoming()
    {
        // Npr. ispitni rok ili ljeto: nema tekućeg, pa je trenutni sljedeći koji počinje.
        var client = await TestUsers.LoggedInClientAsync(factory);
        await SemesterApi.CreateAsync(client, "Prošli", "2020-10-05", "2021-01-24");
        var (laterStart, laterEnd) = SemesterApi.FutureDates(yearsAhead: 3);
        await SemesterApi.CreateAsync(client, "Kasniji", laterStart, laterEnd);
        var nearest = await SemesterApi.CreateAsync(client, "Bliži"); // 2 godine od danas

        Assert.Equal(nearest.Id, (await CurrentAsync(client)).Id);
    }

    [Fact]
    public async Task Current_WithOnlyEnded_IsLatestEnded()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        await SemesterApi.CreateAsync(client, "Stariji", "2020-10-05", "2021-01-24");
        var latest = await SemesterApi.CreateAsync(client, "Noviji", "2021-03-01", "2021-06-20");

        Assert.Equal(latest.Id, (await CurrentAsync(client)).Id);
    }

    [Fact]
    public async Task Current_WithoutSemesters_Returns404()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.GetAsync($"{SemesterApi.Url}/current");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("2030-12-01", "2031-03-22")] // počinje usred postojećeg
    [InlineData("2030-08-01", "2030-11-20")] // završava usred postojećeg
    [InlineData("2031-01-26", "2031-05-17")] // prvi dan = zadnji dan postojećeg
    public async Task Create_OverlappingAnotherSemester_Returns400WithStartDateError(string start, string end)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        await SemesterApi.CreateAsync(client, "Zimski", "2030-10-07", "2031-01-26"); // fiksno: test gleda samo preklapanje

        var response = await client.PostAsJsonAsync(SemesterApi.Url, SemesterApi.Request("Preklapa", start, end));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(["StartDate"], problem!.Errors.Keys);
    }

    [Fact]
    public async Task Create_StartingDayAfterAnotherEnds_IsAllowed()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        await SemesterApi.CreateAsync(client, "Zimski", "2030-10-07", "2031-01-26"); // završava 26/01/2031

        var response = await client.PostAsJsonAsync(SemesterApi.Url,
            SemesterApi.Request("Odmah nakon", "2031-01-27", "2031-05-18"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Update_KeepingOwnDates_IsNotAnOverlap_ButMovingIntoAnotherIs()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var first = await SemesterApi.CreateAsync(client, "Zimski", "2030-10-07", "2031-01-26"); // fiksno: test gleda samo preklapanje
        await SemesterApi.CreateAsync(client, "Ljetni", "2031-03-03", "2031-06-22");
        var url = $"{SemesterApi.Url}/{first.Id}";

        var sameDates = await client.PutAsJsonAsync(url, SemesterApi.Request("Novi naziv", "2030-10-07", "2031-01-26"));
        var intoOther = await client.PutAsJsonAsync(url, SemesterApi.Request("Pomaknut", "2030-12-01", "2031-03-22"));

        Assert.Equal(HttpStatusCode.OK, sameDates.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, intoOther.StatusCode);
    }

    [Fact]
    public async Task InvalidUserTimeZone_FallsBackToZagreb_InsteadOfFailing()
    {
        // UserClock: neispravna zona ne smije srušiti zahtjev (500) — koristi se Europe/Zagreb.
        var client = factory.CreateApiClient();
        var email = await TestUsers.CreateAsync(factory.Services, Roles.Student);
        await TestUsers.ChangeAsync(factory.Services, email, async (userManager, user) =>
        {
            user.TimeZoneId = "Nepostoji/Zona";
            await userManager.UpdateAsync(user);
        });
        (await TestUsers.LoginAsync(client, email)).EnsureSuccessStatusCode();
        var (start, end) = SemesterApi.CurrentDates();
        await SemesterApi.CreateAsync(client, "Tekući", start, end);

        var list = await SemesterApi.ListAsync(client);

        Assert.Equal(SemesterStatus.Current, Assert.Single(list).Status);
    }

    private static async Task<SemesterResponse> CurrentAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<SemesterResponse>($"{SemesterApi.Url}/current"))!;
}
