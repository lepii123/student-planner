using System.Net.Http.Json;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Dtos.Courses;
using StudentPlanner.Api.Dtos.Semesters;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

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

        // Događaji tekućeg i idućeg tjedna, svi valjani (kraj poslije početka, D42), vidljivi u kalendaru.
        var monday = LectureOccurrences.MondayOf(SemesterApi.TodayInZagreb());
        var calendar = await CalendarApi.GetAsync(
            client, monday.ToString("yyyy-MM-dd"), monday.AddDays(14).ToString("yyyy-MM-dd"));
        Assert.Equal(DemoData.Events.Length, calendar.Items.Count(i => i.Source == CalendarSource.Event));
        Assert.Contains(calendar.Items, i => i.Source == CalendarSource.Lecture);
        Assert.Contains(calendar.Items, i => i.Source == CalendarSource.Deadline);

        // Dashboard na videu nije prazan (7.3): napredak danas, stupci tjedna i postotak ispod 100 %.
        var dashboard = await DashboardApi.GetAsync(client);
        Assert.True(dashboard.Today.Completed >= 1);
        Assert.True(dashboard.Today.Total > dashboard.Today.Completed);
        Assert.Equal(
            DemoData.Tasks.Count(t => t.CompletedDaysAgo is not null),
            dashboard.Week.Sum(d => d.Completed));
        Assert.InRange(dashboard.OnTime.Percent!.Value, 1, 99);
    }
}
