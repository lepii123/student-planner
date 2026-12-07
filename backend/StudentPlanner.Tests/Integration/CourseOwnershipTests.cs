using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Courses;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Vlasništvo (PLAN 10.4, 8.4): student B ne može čitati, mijenjati ni brisati kolegij studenta A
/// (404), ne može ga ni stvoriti ni premjestiti u A-ov semestar (400 uz SemesterId), a A-ovi podaci
/// ostaju netaknuti. Polja koja postavlja server ne mogu se podmetnuti (mass assignment).
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class CourseOwnershipTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task OtherUser_GetsNotFoundOnEveryEndpoint_AndCannotChangeAnything()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var ownerSemester = await SemesterApi.CreateAsync(ownerClient);
        var otherSemester = await SemesterApi.CreateAsync(otherClient);
        var course = await CourseApi.CreateAsync(ownerClient, ownerSemester.Id);
        var url = $"{CourseApi.Url}/{course.Id}";

        var responses = new[]
        {
            await otherClient.GetAsync(url),
            await otherClient.PutAsJsonAsync(url, CourseApi.Request(otherSemester.Id, "Preuzeto")),
            await otherClient.DeleteAsync(url),
        };

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        var unchanged = await CourseApi.GetAsync(ownerClient, course.Id);
        Assert.Equal(course.Name, unchanged.Name);
        Assert.Equal(ownerSemester.Id, unchanged.SemesterId);
    }

    [Fact]
    public async Task CannotCreateCourseInOtherUsersSemester()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var ownerSemester = await SemesterApi.CreateAsync(ownerClient);

        var response = await otherClient.PostAsJsonAsync(CourseApi.Url, CourseApi.Request(ownerSemester.Id));

        await AssertSemesterIdErrorAsync(response);
        Assert.Empty(await CourseApi.ListAsync(ownerClient));
    }

    [Fact]
    public async Task CannotMoveOwnCourseIntoOtherUsersSemester()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var ownerSemester = await SemesterApi.CreateAsync(ownerClient);
        var otherSemester = await SemesterApi.CreateAsync(otherClient);
        var course = await CourseApi.CreateAsync(otherClient, otherSemester.Id);

        var response = await otherClient.PutAsJsonAsync($"{CourseApi.Url}/{course.Id}",
            CourseApi.Request(ownerSemester.Id));

        await AssertSemesterIdErrorAsync(response);
        Assert.Equal(otherSemester.Id, (await CourseApi.GetAsync(otherClient, course.Id)).SemesterId);
    }

    [Fact]
    public async Task List_ShowsOnlyOwnCourses_EvenWithOtherUsersSemesterId()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var ownerSemester = await SemesterApi.CreateAsync(ownerClient);
        await CourseApi.CreateAsync(ownerClient, ownerSemester.Id);

        Assert.Empty(await CourseApi.ListAsync(otherClient));
        Assert.Empty(await CourseApi.ListAsync(otherClient, ownerSemester.Id));
    }

    [Fact]
    public async Task Create_IgnoresServerControlledFields()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);

        var response = await client.PostAsJsonAsync(CourseApi.Url, new
        {
            name = "Baze podataka",
            color = "#6C5DD3",
            ects = 6,
            semesterId = semester.Id,
            finalGrade = 5,              // ocjena se ne upisuje ovdje (Faza 4)
            userId = "neki-drugi-korisnik",
            id = 424242,
        });

        response.EnsureSuccessStatusCode();
        var course = (await response.Content.ReadFromJsonAsync<CourseResponse>())!;
        Assert.Null(course.FinalGrade);
        Assert.NotEqual(424242, course.Id);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{CourseApi.Url}/{course.Id}")).StatusCode);
    }

    private static async Task AssertSemesterIdErrorAsync(HttpResponseMessage response) =>
        Assert.Equal(["SemesterId"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
}
