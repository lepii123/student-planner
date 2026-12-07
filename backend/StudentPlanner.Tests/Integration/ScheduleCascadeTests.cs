using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Data;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Brisanje kolegija briše njegov raspored, a brisanje semestra kolegije s rasporedom (8.3, D34).
/// Provjera ide izravno u bazu: kroz API se termini obrisanog kolegija ionako ne vide (404),
/// pa bi test prošao i da redci ostanu u tablici.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class ScheduleCascadeTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task DeleteCourse_DeletesItsSchedule_AndKeepsOtherCourses()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var (deletedCourseId, keptCourseId) = await ScheduleApi.TwoCoursesAsync(client);
        await ScheduleApi.CreateAsync(client, deletedCourseId);
        await ScheduleApi.CreateAsync(client, deletedCourseId);
        var kept = await ScheduleApi.CreateAsync(client, keptCourseId);

        (await client.DeleteAsync($"{CourseApi.Url}/{deletedCourseId}")).EnsureSuccessStatusCode();

        Assert.Equal(0, await SlotCountAsync(deletedCourseId));
        Assert.Equal([kept.Id], (await ScheduleApi.ListAsync(client, keptCourseId)).Select(s => s.Id));
    }

    [Fact]
    public async Task DeleteSemester_DeletesScheduleOfItsCourses()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);
        var course = await CourseApi.CreateAsync(client, semester.Id);
        await ScheduleApi.CreateAsync(client, course.Id);

        (await client.DeleteAsync($"{SemesterApi.Url}/{semester.Id}")).EnsureSuccessStatusCode();

        Assert.Equal(0, await SlotCountAsync(course.Id));
    }

    private async Task<int> SlotCountAsync(int courseId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.CourseScheduleSlots.CountAsync(s => s.CourseId == courseId);
    }
}
