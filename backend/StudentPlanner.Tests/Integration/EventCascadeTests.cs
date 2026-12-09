namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Brisanje i događaji (PLAN 8.3, D34): brisanje kolegija ili semestra događaje NE briše nego im
/// postavlja CourseId = null.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class EventCascadeTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task DeleteCourse_KeepsEvents_WithoutCourse()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var created = await EventApi.CreateAsync(client, EventApi.Request(courseId: courseId));

        (await client.DeleteAsync($"{CourseApi.Url}/{courseId}")).EnsureSuccessStatusCode();

        var kept = await EventApi.GetAsync(client, created.Id);
        Assert.Null(kept.CourseId);
        Assert.Null(kept.CourseName);
    }

    [Fact]
    public async Task DeleteSemester_KeepsEventsOfItsCourses_WithoutCourse()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);
        var course = await CourseApi.CreateAsync(client, semester.Id);
        var created = await EventApi.CreateAsync(client, EventApi.Request(courseId: course.Id));

        (await client.DeleteAsync($"{SemesterApi.Url}/{semester.Id}")).EnsureSuccessStatusCode();

        Assert.Null((await EventApi.GetAsync(client, created.Id)).CourseId);
    }
}
