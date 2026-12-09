using System.Net.Http.Json;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Courses;
using StudentPlanner.Api.Dtos.Semesters;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Demo podaci za demo studenta (D40): stvaraju se jednom, kroz API izgledaju kao pravi podaci
/// (statusi semestara, "kasni"/"hitno") i drugo pokretanje ništa ne duplira.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class DemoDataSeederTests(TestWebApplicationFactory factory)
{
    private const string DemoPassword = "demo1234";

    [Fact]
    public async Task Seed_CreatesSemestersCoursesScheduleAndTasks_Once()
    {
        await DemoUserSeeder.SeedAsync(factory.Services, DemoPassword);

        await DemoDataSeeder.SeedAsync(factory.Services);
        var second = await DemoDataSeeder.SeedAsync(factory.Services); // već ima semestre

        Assert.False(second);
        var client = factory.CreateApiClient();
        await TestUsers.LoginAsync(client, DemoDataSeeder.StudentEmail, DemoPassword);

        var semesters = (await client.GetFromJsonAsync<List<SemesterResponse>>("/api/v1/semesters"))!;
        Assert.Equal(
            [SemesterStatus.Upcoming, SemesterStatus.Current, SemesterStatus.Ended], // poredak enuma
            semesters.Select(s => s.Status).Order());

        var courses = (await client.GetFromJsonAsync<List<CourseResponse>>("/api/v1/courses"))!;
        Assert.Equal(
            DemoData.CurrentCourses.Length + DemoData.PastCourses.Length + DemoData.UpcomingCourses.Length,
            courses.Count);

        var tasks = await TaskApi.ListAsync(client, "?pageSize=100");
        Assert.Equal(DemoData.Tasks.Length, tasks.TotalCount);
        Assert.Contains(tasks.Items, t => t.IsOverdue);                       // ima zadataka koji kasne
        Assert.Contains(tasks.Items, t => t.IsUrgent && !t.IsOverdue);        // i hitnih koji (još) ne kasne
        Assert.Contains(tasks.Items, t => t.Status == TaskItemStatus.Completed && t.CompletedAtUtc is not null);
        Assert.Contains(tasks.Items, t => t.CourseId is null);
        Assert.Contains(tasks.Items, t => t.SubtaskCount > 0 && t.SubtasksDone > 0);
    }
}
