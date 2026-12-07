using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Courses;

namespace StudentPlanner.Tests.Integration;

/// <summary>/api/v1/courses: CRUD, filtriranje po semestru i validacija (PLAN 8.1, 9.2).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class CourseEndpointsTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Create_Returns201WithLocationAndData()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);

        var response = await client.PostAsJsonAsync(CourseApi.Url,
            CourseApi.Request(semester.Id, "  Baze podataka ", " BP ", "#6c5dd3", 6));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var course = (await response.Content.ReadFromJsonAsync<CourseResponse>())!;
        Assert.Equal($"{CourseApi.Url}/{course.Id}", response.Headers.Location?.AbsolutePath);
        Assert.Equal(semester.Id, course.SemesterId);
        Assert.Equal("Baze podataka", course.Name); // obrezano
        Assert.Equal("BP", course.Abbreviation);
        Assert.Equal("#6C5DD3", course.Color);      // velika slova, jedan oblik u bazi
        Assert.Equal(6, course.Ects);
        Assert.Null(course.FinalGrade);             // ocjena se upisuje u Fazi 4
    }

    [Fact]
    public async Task Create_EmptyAbbreviation_IsStoredAsNull()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);

        var response = await client.PostAsJsonAsync(CourseApi.Url,
            CourseApi.Request(semester.Id, abbreviation: "   "));

        // Prvo status: tijelo greške (400) bi se također pročitalo s Abbreviation = null.
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var course = (await response.Content.ReadFromJsonAsync<CourseResponse>())!;
        Assert.Null((await CourseApi.GetAsync(client, course.Id)).Abbreviation); // i u bazi
    }

    [Fact]
    public async Task List_SortedByName_AndFilteredBySemester()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var winter = await SemesterApi.CreateAsync(client, "Zimski", "2030-10-07", "2031-01-26");
        var summer = await SemesterApi.CreateAsync(client, "Ljetni", "2031-03-03", "2031-06-22");
        var databases = await CourseApi.CreateAsync(client, winter.Id, "Baze podataka");
        var algorithms = await CourseApi.CreateAsync(client, winter.Id, "Algoritmi");
        var web = await CourseApi.CreateAsync(client, summer.Id, "Web programiranje");

        var all = await CourseApi.ListAsync(client);
        var winterOnly = await CourseApi.ListAsync(client, winter.Id);

        Assert.Equal([algorithms.Id, databases.Id, web.Id], all.Select(c => c.Id));
        Assert.Equal([algorithms.Id, databases.Id], winterOnly.Select(c => c.Id));
    }

    [Fact]
    public async Task Update_ChangesFields_AndCanMoveToAnotherSemester()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var winter = await SemesterApi.CreateAsync(client, "Zimski", "2030-10-07", "2031-01-26");
        var summer = await SemesterApi.CreateAsync(client, "Ljetni", "2031-03-03", "2031-06-22");
        var course = await CourseApi.CreateAsync(client, winter.Id);

        var response = await client.PutAsJsonAsync($"{CourseApi.Url}/{course.Id}",
            CourseApi.Request(summer.Id, "Napredne baze", "NBP", "#22C55E", 5));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await CourseApi.GetAsync(client, course.Id);
        Assert.Equal(summer.Id, updated.SemesterId);
        Assert.Equal("Napredne baze", updated.Name);
        Assert.Equal("#22C55E", updated.Color);
        Assert.Equal(5, updated.Ects);
    }

    [Fact]
    public async Task Delete_Returns204_ThenGetReturns404()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);
        var course = await CourseApi.CreateAsync(client, semester.Id);

        var delete = await client.DeleteAsync($"{CourseApi.Url}/{course.Id}");
        var get = await client.GetAsync($"{CourseApi.Url}/{course.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Theory]
    [InlineData("", "#6C5DD3", 6, "Name")]
    [InlineData("Baze", "plava", 6, "Color")]
    [InlineData("Baze", "#6C5DD", 6, "Color")]
    [InlineData("Baze", "#6C5DD3", 0, "Ects")]
    [InlineData("Baze", "#6C5DD3", 31, "Ects")]
    public async Task Create_InvalidField_Returns400WithThatField(string name, string color, int ects, string field)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);

        var response = await client.PostAsJsonAsync(CourseApi.Url,
            CourseApi.Request(semester.Id, name, color: color, ects: ects));

        Assert.Equal([field], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Create_TooLongAbbreviation_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);

        var response = await client.PostAsJsonAsync(CourseApi.Url,
            CourseApi.Request(semester.Id, abbreviation: "PREDUGAKRATICA"));

        Assert.Equal(["Abbreviation"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Create_WithoutEctsAndSemester_Returns400ForBoth()
    {
        // [Required] na int? — izostavljen broj ne smije tiho postati 0.
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(CourseApi.Url,
            new { name = "Baze podataka", color = "#6C5DD3" });

        Assert.Equal(["Ects", "SemesterId"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys.Order());
    }

    [Fact]
    public async Task Update_InvalidField_Returns400_AndChangesNothing()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);
        var course = await CourseApi.CreateAsync(client, semester.Id);

        var response = await client.PutAsJsonAsync($"{CourseApi.Url}/{course.Id}",
            CourseApi.Request(semester.Id, name: ""));

        Assert.Equal(["Name"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
        Assert.Equal(course.Name, (await CourseApi.GetAsync(client, course.Id)).Name);
    }

    [Fact]
    public async Task Create_NonExistingSemester_Returns400WithSemesterIdError()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(CourseApi.Url, CourseApi.Request(semesterId: 999999));

        Assert.Equal(["SemesterId"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task List_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(CourseApi.Url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
