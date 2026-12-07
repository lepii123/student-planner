using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Data;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Brisanje i zadaci (PLAN 8.3): brisanje kolegija ili semestra zadatke NE briše nego im postavlja
/// CourseId = null; brisanje zadatka briše podzadatke (provjera izravno u bazi, jer ih kroz API
/// obrisanog zadatka ionako nema).
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class TaskCascadeTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task DeleteCourse_KeepsTasks_WithoutCourse()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(courseId: courseId));

        (await client.DeleteAsync($"{CourseApi.Url}/{courseId}")).EnsureSuccessStatusCode();

        var kept = await TaskApi.GetAsync(client, task.Id);
        Assert.Null(kept.CourseId);
        Assert.Null(kept.CourseName);
    }

    [Fact]
    public async Task DeleteSemester_KeepsTasksOfItsCourses_WithoutCourse()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);
        var course = await CourseApi.CreateAsync(client, semester.Id);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(courseId: course.Id));

        (await client.DeleteAsync($"{SemesterApi.Url}/{semester.Id}")).EnsureSuccessStatusCode();

        Assert.Null((await TaskApi.GetAsync(client, task.Id)).CourseId);
    }

    [Fact]
    public async Task DeleteTask_DeletesItsSubtasks()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(subtasks: [new("A"), new("B")]));

        (await client.DeleteAsync($"{TaskApi.Url}/{task.Id}")).EnsureSuccessStatusCode();

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(0, await db.Subtasks.CountAsync(s => s.TaskItemId == task.Id));
    }
}
