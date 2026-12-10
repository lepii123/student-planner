using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// GET /api/v1/dashboard (PLAN 7.2–7.4, 9.2, D45). Testovi koriste stvarni sat, pa su datumi
/// relativni prema današnjem danu u Zagrebu (kao testovi „hitno“/„kasni“ za zadatke).
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class DashboardEndpointsTests(TestWebApplicationFactory factory)
{
    private static readonly DateOnly Today = SemesterApi.TodayInZagreb();

    [Fact]
    public async Task NewUser_EmptyDashboard()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var dashboard = await DashboardApi.GetAsync(client);

        Assert.False(dashboard.HasSemesters);
        Assert.Empty(dashboard.Urgent.Items);
        Assert.Equal(0, dashboard.Urgent.TotalCount);
        Assert.Empty(dashboard.Exams);
        Assert.Equal((0, 0), (dashboard.Today.Completed, dashboard.Today.Total));
        Assert.Equal(7, dashboard.Week.Count);
        Assert.Equal(DayOfWeek.Monday, dashboard.Week[0].Date.DayOfWeek);
        Assert.All(dashboard.Week, day => Assert.Equal(0, day.Completed));
        Assert.Equal((0, 0, (int?)null), (dashboard.OnTime.Completed, dashboard.OnTime.OnTime, dashboard.OnTime.Percent));
        Assert.Empty(dashboard.Schedule);
    }

    [Fact]
    public async Task Urgent_FirstSixAndTotal_InSameOrderAsTaskList()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        for (var i = 0; i < 8; i++)
        {
            // Kasni (−5 … −2), danas, sutra i dva hitnog prioriteta bez roka.
            var dueDate = i < 6 ? Today.AddDays(i - 4) : (DateOnly?)null;
            await TaskApi.CreateAsync(client, TaskApi.Request(
                $"Hitan {i}", dueDate: dueDate, priority: i < 6 ? TaskPriority.Low : TaskPriority.Urgent));
        }
        await TaskApi.CreateAsync(client, TaskApi.Request("Nije hitan", dueDate: Today.AddDays(30)));

        var dashboard = await DashboardApi.GetAsync(client);
        var list = await TaskApi.ListAsync(client, "?urgent=true");

        Assert.Equal(8, dashboard.Urgent.TotalCount);
        Assert.Equal(list.Items.Take(6).Select(t => t.Id), dashboard.Urgent.Items.Select(t => t.Id));
        Assert.All(dashboard.Urgent.Items, t => Assert.True(t.IsUrgent));
        Assert.True(dashboard.Urgent.Items[0].IsOverdue);                   // kasni su prvi (7.2)
    }

    [Fact]
    public async Task Exams_NearestThreeOpen_FromToday()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var inThreeDays = await TaskApi.CreateAsync(client, TaskApi.Request(
            "Ispit BP", TaskType.Exam, courseId: courseId, dueDate: Today.AddDays(3), estimatedMinutes: 480));
        var tomorrow = await TaskApi.CreateAsync(client, TaskApi.Request(
            "Kolokvij", TaskType.Colloquium, dueDate: Today.AddDays(1), dueTime: new TimeOnly(10, 0)));
        var inTenDays = await TaskApi.CreateAsync(client, TaskApi.Request("Ispit 2", TaskType.Exam, dueDate: Today.AddDays(10)));
        await TaskApi.CreateAsync(client, TaskApi.Request("Kasniji", TaskType.Exam, dueDate: Today.AddDays(20)));
        await TaskApi.CreateAsync(client, TaskApi.Request("Prošli", TaskType.Exam, dueDate: Today.AddDays(-2)));
        await TaskApi.CreateAsync(client, TaskApi.Request("Seminar", TaskType.Seminar, dueDate: Today.AddDays(1)));
        var done = await TaskApi.CreateAsync(client, TaskApi.Request("Završen", TaskType.Exam, dueDate: Today.AddDays(2)));
        await TaskApi.ChangeStatusAsync(client, done.Id, TaskItemStatus.Completed);

        var exams = (await DashboardApi.GetAsync(client)).Exams;

        Assert.Equal([tomorrow.Id, inThreeDays.Id, inTenDays.Id], exams.Select(e => e.TaskId));
        Assert.Equal((TaskType.Colloquium, new TimeOnly(10, 0)), (exams[0].Type, exams[0].DueTime));
        var exam = exams[1];
        Assert.Equal(("Ispit BP", "Baze podataka", "#6C5DD3"), (exam.Title, exam.CourseName, exam.CourseColor));
        Assert.Equal((Today.AddDays(3), (int?)480), (exam.DueDate, exam.EstimatedMinutes));
    }

    [Fact]
    public async Task Productivity_TodayWeekAndOnTime()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var dueToday = await TaskApi.CreateAsync(client, TaskApi.Request("Danas", dueDate: Today));
        var late = await TaskApi.CreateAsync(client, TaskApi.Request("Kasni", dueDate: Today.AddDays(-5)));
        var noDue = await TaskApi.CreateAsync(client, TaskApi.Request("Bez roka"));
        await TaskApi.CreateAsync(client, TaskApi.Request("Danas otvoren", dueDate: Today));
        var cancelled = await TaskApi.CreateAsync(client, TaskApi.Request("Danas otkazan", dueDate: Today));
        foreach (var task in new[] { dueToday, late, noDue })
        {
            await TaskApi.ChangeStatusAsync(client, task.Id, TaskItemStatus.Completed);
        }
        await TaskApi.ChangeStatusAsync(client, cancelled.Id, TaskItemStatus.Cancelled);

        var dashboard = await DashboardApi.GetAsync(client);

        Assert.Equal((1, 2), (dashboard.Today.Completed, dashboard.Today.Total));                 // bez otkazanog
        Assert.Equal(3, dashboard.Week.Single(day => day.Date == Today).Completed);             // i bez roka
        Assert.Equal(3, dashboard.Week.Sum(day => day.Completed));
        Assert.Equal((2, 1, (int?)50), (dashboard.OnTime.Completed, dashboard.OnTime.OnTime, dashboard.OnTime.Percent));
    }

    [Fact]
    public async Task OnTime_OnlyLastThirtyDays()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var recent = await TaskApi.CreateAsync(client, TaskApi.Request("Nedavno", dueDate: Today.AddDays(-40)));
        var old = await TaskApi.CreateAsync(client, TaskApi.Request("Davno", dueDate: Today.AddDays(-40)));
        await TaskApi.ChangeStatusAsync(client, recent.Id, TaskItemStatus.Completed);
        await TaskApi.ChangeStatusAsync(client, old.Id, TaskItemStatus.Completed);
        // Kroz API se završava samo „sada“, pa se stariji završetak postavlja izravno u bazi.
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var oldUtc = DateTime.UtcNow.AddDays(-31);
            await db.TaskItems.Where(t => t.Id == old.Id)
                .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.CompletedAtUtc, oldUtc));
        }

        var onTime = (await DashboardApi.GetAsync(client)).OnTime;

        Assert.Equal((1, 0, (int?)0), (onTime.Completed, onTime.OnTime, onTime.Percent));       // samo „Nedavno“ (kasno)
    }

    [Fact]
    public async Task Schedule_OnlyTodaysItems_IncludingLectures()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var (start, end) = SemesterApi.CurrentDates();
        var semester = await SemesterApi.CreateAsync(client, "Tekući", start, end);
        var courseId = await ScheduleApi.NewCourseAsync(client, semester.Id);
        var slot = await ScheduleApi.CreateAsync(client, courseId,
            ScheduleApi.Request(DashboardApi.TodayWeekday(), "08:00", "10:00"));
        var todayEvent = await EventApi.CreateAsync(client, EventApi.Request(
            start: DashboardApi.TodayAtUtc(12), end: DashboardApi.TodayAtUtc(13)));
        await EventApi.CreateAsync(client, EventApi.Request(
            "Sutra", start: DashboardApi.TodayAtUtc(12).AddDays(1), end: DashboardApi.TodayAtUtc(13).AddDays(1)));
        var deadline = await TaskApi.CreateAsync(client, TaskApi.Request("Rok danas", dueDate: Today));

        var dashboard = await DashboardApi.GetAsync(client);

        Assert.True(dashboard.HasSemesters);
        Assert.Equal(
            [$"task:{deadline.Id}", $"slot:{slot.Id}:{Today:yyyy-MM-dd}", $"event:{todayEvent.Id}"],
            dashboard.Schedule.Select(item => item.Id));
        Assert.Equal(CalendarSource.Lecture, dashboard.Schedule[1].Source);
    }

    [Fact]
    public async Task WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(DashboardApi.Url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
