using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Pravila zadataka (PLAN 7.1 rok, 7.2 "kasni" i "hitno") s fiksnim lokalnim "sada".</summary>
public sealed class TaskRulesTests
{
    // Četvrtak 26. 11. 2026. u 14:30 po lokalnom vremenu korisnika.
    private static readonly DateTime Now = new(2026, 11, 26, 14, 30, 0);

    private static TaskItem Task(
        string? dueDate = null, string? dueTime = null,
        TaskItemStatus status = TaskItemStatus.Todo, TaskPriority priority = TaskPriority.Medium) => new()
    {
        Status = status,
        Priority = priority,
        DueDate = dueDate is null ? null : DateOnly.Parse(dueDate),
        DueTime = dueTime is null ? null : TimeOnly.Parse(dueTime),
    };

    [Theory]
    [InlineData(TaskItemStatus.Todo, true)]
    [InlineData(TaskItemStatus.InProgress, true)]
    [InlineData(TaskItemStatus.Completed, false)]
    [InlineData(TaskItemStatus.Cancelled, false)]
    public void IsOpen_OnlyTodoAndInProgress(TaskItemStatus status, bool expected)
    {
        Assert.Equal(expected, TaskRules.IsOpen(status));
    }

    [Theory]
    [InlineData("2026-11-26 23:59:59.9", false)] // zadnji djelić roka — još ne kasni
    [InlineData("2026-11-27 00:00:00", true)]    // ponoć: počeo je idući dan
    public void IsDuePassed_WithoutTime_OnlyFromMidnight(string now, bool expected)
    {
        // 7.1: "rok u četvrtak" vrijedi cijeli četvrtak; kasni tek od petka.
        Assert.Equal(expected, TaskRules.IsDuePassed(new DateOnly(2026, 11, 26), null, DateTime.Parse(now)));
    }

    [Fact]
    public void IsDuePassed_WithTime_AsSoonAsTimePasses_AndNeverWithoutDue()
    {
        var due = new DateOnly(2026, 11, 26);
        Assert.False(TaskRules.IsDuePassed(due, new TimeOnly(9, 0), new DateTime(2026, 11, 26, 9, 0, 0)));
        Assert.True(TaskRules.IsDuePassed(due, new TimeOnly(9, 0), new DateTime(2026, 11, 26, 9, 0, 1)));
        Assert.False(TaskRules.IsDuePassed(null, null, Now));
    }

    [Theory]
    [InlineData("2026-11-25", null, true)]      // jučer
    [InlineData("2026-11-26", null, false)]     // danas bez vremena — vrijedi do kraja dana
    [InlineData("2026-11-26", "14:00", true)]   // danas, vrijeme je prošlo
    [InlineData("2026-11-26", "14:30", false)]  // upravo sada — još ne kasni
    [InlineData("2026-11-26", "18:00", false)]  // danas, još ima vremena
    [InlineData("2026-11-27", null, false)]     // sutra
    [InlineData(null, null, false)]             // bez roka nikad ne kasni
    public void IsOverdue_OpenTask_WhenDueMomentPassed(string? dueDate, string? dueTime, bool expected)
    {
        Assert.Equal(expected, TaskRules.IsOverdue(Task(dueDate, dueTime), Now));
    }

    [Theory]
    [InlineData(TaskItemStatus.Completed)]
    [InlineData(TaskItemStatus.Cancelled)]
    public void IsOverdue_ClosedTask_Never(TaskItemStatus status)
    {
        Assert.False(TaskRules.IsOverdue(Task("2026-11-01", status: status), Now));
    }

    [Theory]
    [InlineData("2026-11-20", TaskPriority.Low, true)]     // kasni
    [InlineData("2026-11-26", TaskPriority.Low, true)]     // rok danas
    [InlineData("2026-11-27", TaskPriority.Low, true)]     // rok sutra
    [InlineData("2026-11-28", TaskPriority.Low, false)]    // prekosutra
    [InlineData("2026-11-28", TaskPriority.High, false)]   // High nije Urgent
    [InlineData("2026-12-20", TaskPriority.Urgent, true)]  // Urgent, rok daleko
    [InlineData(null, TaskPriority.Urgent, true)]          // Urgent bez roka
    [InlineData(null, TaskPriority.High, false)]           // bez roka, nije Urgent
    public void IsUrgent_OpenTask(string? dueDate, TaskPriority priority, bool expected)
    {
        Assert.Equal(expected, TaskRules.IsUrgent(Task(dueDate, priority: priority), Now));
    }

    [Fact]
    public void IsUrgent_TomorrowAcrossMonthEnd()
    {
        // 30. 11. → sutra je 1. 12.
        var now = new DateTime(2026, 11, 30, 10, 0, 0);
        Assert.True(TaskRules.IsUrgent(Task("2026-12-01"), now));
        Assert.False(TaskRules.IsUrgent(Task("2026-12-02"), now));
    }

    [Theory]
    [InlineData(TaskItemStatus.Completed)]
    [InlineData(TaskItemStatus.Cancelled)]
    public void IsUrgent_ClosedTask_Never(TaskItemStatus status)
    {
        Assert.False(TaskRules.IsUrgent(Task("2026-11-20", status: status, priority: TaskPriority.Urgent), Now));
    }

    [Fact]
    public void CompletedAt_EnteringCompleted_SetsNow()
    {
        var nowUtc = new DateTime(2026, 11, 26, 13, 30, 0, DateTimeKind.Utc);
        Assert.Equal(nowUtc, TaskRules.CompletedAtAfter(TaskItemStatus.InProgress, TaskItemStatus.Completed, null, nowUtc));
    }

    [Fact]
    public void CompletedAt_StayingCompleted_KeepsOriginalMoment()
    {
        var completed = new DateTime(2026, 11, 20, 8, 0, 0, DateTimeKind.Utc);
        var nowUtc = new DateTime(2026, 11, 26, 13, 30, 0, DateTimeKind.Utc);
        Assert.Equal(completed,
            TaskRules.CompletedAtAfter(TaskItemStatus.Completed, TaskItemStatus.Completed, completed, nowUtc));
    }

    [Theory]
    [InlineData(TaskItemStatus.Todo)]
    [InlineData(TaskItemStatus.InProgress)]
    [InlineData(TaskItemStatus.Cancelled)]
    public void CompletedAt_LeavingCompleted_IsCleared(TaskItemStatus newStatus)
    {
        var completed = new DateTime(2026, 11, 20, 8, 0, 0, DateTimeKind.Utc);
        Assert.Null(TaskRules.CompletedAtAfter(TaskItemStatus.Completed, newStatus, completed, DateTime.UtcNow));
    }
}
