using System.Net;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Veza semestra i kolegija: broj kolegija u semestru i brisanje semestra s kolegijima
/// (PLAN 8.3, D34: brisanje semestra briše i njegove kolegije; drugi semestri ostaju netaknuti).
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class SemesterCoursesTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Semester_ReportsItsCourseCount()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var winter = await SemesterApi.CreateAsync(client, "Zimski", "2030-10-07", "2031-01-26");
        var summer = await SemesterApi.CreateAsync(client, "Ljetni", "2031-03-03", "2031-06-22");
        await CourseApi.CreateAsync(client, winter.Id, "Baze podataka");
        await CourseApi.CreateAsync(client, winter.Id, "Algoritmi");

        var list = await SemesterApi.ListAsync(client);
        var single = await SemesterApi.GetAsync(client, winter.Id);

        Assert.Equal(2, list.Single(s => s.Id == winter.Id).CourseCount);
        Assert.Equal(0, list.Single(s => s.Id == summer.Id).CourseCount);
        Assert.Equal(2, single.CourseCount);
    }

    [Fact]
    public async Task DeleteSemester_DeletesItsCourses_AndKeepsOthers()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var winter = await SemesterApi.CreateAsync(client, "Zimski", "2030-10-07", "2031-01-26");
        var summer = await SemesterApi.CreateAsync(client, "Ljetni", "2031-03-03", "2031-06-22");
        var deleted = await CourseApi.CreateAsync(client, winter.Id, "Baze podataka");
        var kept = await CourseApi.CreateAsync(client, summer.Id, "Web programiranje");

        var response = await client.DeleteAsync($"{SemesterApi.Url}/{winter.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"{CourseApi.Url}/{deleted.Id}")).StatusCode);
        Assert.Equal([kept.Id], (await CourseApi.ListAsync(client)).Select(c => c.Id));
    }
}
