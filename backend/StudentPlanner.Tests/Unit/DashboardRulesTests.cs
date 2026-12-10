using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;
using static StudentPlanner.Api.Services.DashboardRules;

namespace StudentPlanner.Tests.Unit;

/// <summary>Pravila dashboarda (PLAN 7.3 produktivnost, 7.4 odbrojavanje, D45) s fiksnim „danas“.</summary>
public sealed class DashboardRulesTests
{
    // Četvrtak 26. 11. 2026. (zimsko vrijeme, Zagreb = UTC+1); tjedan počinje u ponedjeljak 23. 11.
    private static readonly DateOnly Today = new(2026, 11, 26);
    private static readonly TimeZoneInfo Zagreb = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zagreb");

    private static DateTime Utc(string value) => DateTime.SpecifyKind(DateTime.Parse(value), DateTimeKind.Utc);

    private static TaskItem Exam(
        int id, string? dueDate, string? dueTime = null, TaskType type = TaskType.Exam,
        TaskItemStatus status = TaskItemStatus.Todo) => new()
    {
        Id = id,
        Type = type,
        Status = status,
        DueDate = dueDate is null ? null : DateOnly.Parse(dueDate),
        DueTime = dueTime is null ? null : TimeOnly.Parse(dueTime),
    };

    [Fact]
    public void Exams_OnlyOpenExamsAndColloquiums_FromToday()
    {
        TaskItem[] tasks =
        [
            Exam(1, "2026-11-30"),
            Exam(2, "2026-11-27", type: TaskType.Colloquium),
            Exam(3, "2026-11-26", "08:00"),                                // danas, vrijeme prošlo: i dalje „danas“
            Exam(4, "2026-11-25"),                                         // jučer
            Exam(5, "2026-11-28", type: TaskType.Seminar),
            Exam(6, "2026-11-28", status: TaskItemStatus.Completed),
            Exam(7, "2026-11-28", status: TaskItemStatus.Cancelled),
            Exam(8, null),
        ];

        Assert.Equal([3, 2, 1], Exams(tasks.AsQueryable(), Today).Select(t => t.Id));
    }

    [Fact]
    public void Exams_NearestThree_TimedBeforeAllDayOnSameDay()
    {
        TaskItem[] tasks =
        [
            Exam(1, "2026-12-10"),
            Exam(2, "2026-12-01"),                                         // bez vremena = kraj dana
            Exam(3, "2026-12-01", "09:00"),
            Exam(4, "2026-12-01", "08:00", status: TaskItemStatus.InProgress),
        ];

        Assert.Equal([4, 3, 2], Exams(tasks.AsQueryable(), Today).Select(t => t.Id));
    }

    [Theory]
    [InlineData(null, "2026-11-26T22:59:00", true)]   // 23:59 lokalno, zadnja minuta dana roka
    [InlineData(null, "2026-11-26T23:00:00", false)]  // ponoć: rok je prošao
    [InlineData("10:00", "2026-11-26T09:00:00", true)] // točno u 10:00 lokalno
    [InlineData("10:00", "2026-11-26T09:00:30", false)] // sekunde poslije roka su već kasno
    [InlineData("10:00", "2026-11-26T09:01:00", false)]
    [InlineData(null, "2026-11-20T08:00:00", true)]   // završen prije roka
    public void IsOnTime_UntilDeadlineInUserZone(string? dueTime, string completedAtUtc, bool expected)
    {
        var task = new CompletedDeadline(
            Today, dueTime is null ? null : TimeOnly.Parse(dueTime), Utc(completedAtUtc));

        Assert.Equal(expected, IsOnTime(task, Zagreb));
    }

    [Fact]
    public void IsOnTime_ValueFromDatabaseWithoutKind_IsTreatedAsUtc()
    {
        var unspecified = DateTime.Parse("2026-11-26T23:00:00");           // kao iz MySQL-a

        Assert.False(IsOnTime(new CompletedDeadline(Today, null, unspecified), Zagreb));
    }

    [Theory]
    [InlineData(0, 0, null)]
    [InlineData(0, 4, 0)]
    [InlineData(2, 3, 67)]
    [InlineData(1, 8, 13)]   // 12,5 → 13
    [InlineData(5, 5, 100)]
    public void Percent_RoundedWholeNumber_NullWithoutData(int part, int total, int? expected)
    {
        Assert.Equal(expected, Percent(part, total));
    }

    [Fact]
    public void OnTime_CountsCompletedAndOnTime()
    {
        CompletedDeadline[] completed =
        [
            new(Today, null, Utc("2026-11-26T10:00:00")),
            new(Today, null, Utc("2026-11-27T10:00:00")),                   // dan kasnije
            new(Today, TimeOnly.Parse("12:00"), Utc("2026-11-26T10:00:00")),
        ];

        var result = OnTime(completed, Zagreb);

        Assert.Equal((3, 2, (int?)67), (result.Completed, result.OnTime, result.Percent));
    }

    [Fact]
    public void Week_SevenDaysFromMonday_ByLocalDay()
    {
        DateTime[] completedAt =
        [
            Utc("2026-11-22T22:30:00"),   // nedjelja 23:30 lokalno: prošli tjedan, ne broji se
            Utc("2026-11-22T23:30:00"),   // ponedjeljak 00:30 lokalno
            Utc("2026-11-25T08:00:00"),
            Utc("2026-11-25T18:00:00"),
            Utc("2026-11-29T22:59:00"),   // nedjelja 23:59 lokalno
            Utc("2026-11-29T23:00:00"),   // idući ponedjeljak lokalno: ne broji se
        ];

        var week = Week(Today, completedAt, Zagreb);

        Assert.Equal(
            ["2026-11-23", "2026-11-24", "2026-11-25", "2026-11-26", "2026-11-27", "2026-11-28", "2026-11-29"],
            week.Select(d => d.Date.ToString("yyyy-MM-dd")));
        Assert.Equal([1, 0, 2, 0, 0, 0, 1], week.Select(d => d.Completed));
    }

    [Fact]
    public void Week_OnSunday_StillStartsOnMonday()
    {
        var week = Week(new DateOnly(2026, 11, 29), [], Zagreb);

        Assert.Equal(new DateOnly(2026, 11, 23), week[0].Date);
        Assert.All(week, day => Assert.Equal(0, day.Completed));
    }
}
