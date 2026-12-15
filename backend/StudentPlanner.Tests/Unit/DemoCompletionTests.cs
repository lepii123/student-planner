using StudentPlanner.Api.Data;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Trenutak završetka demo zadatka (DemoDataSeeder.CompletedAtUtc, D40) s fiksnim „danas“.</summary>
public sealed class DemoCompletionTests
{
    private static readonly TimeZoneInfo Zagreb = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zagreb");

    // Četvrtak 26. 11. 2026. u 10:30 po lokalnom (zimsko vrijeme, Zagreb = UTC+1); ponedjeljak je 23. 11.
    private static readonly DateOnly Thursday = new(2026, 11, 26);
    private static readonly DateTime ThursdayNowUtc = Utc("2026-11-26T09:30:00");

    private static DateTime Utc(string value) => DateTime.SpecifyKind(DateTime.Parse(value), DateTimeKind.Utc);

    private static DemoData.TaskSeed Seed(
        TaskItemStatus status = TaskItemStatus.Completed, int? dueInDays = -2, int? completedDaysAgo = null,
        string? dueTime = null) =>
        new("Zadatak", null, TaskType.Other, TaskPriority.Medium, dueInDays, dueTime, Status: status,
            CompletedDaysAgo: completedDaysAgo);

    [Theory]
    [InlineData(TaskItemStatus.Todo)]
    [InlineData(TaskItemStatus.InProgress)]
    [InlineData(TaskItemStatus.Cancelled)]
    public void NotCompleted_HasNoCompletionTime(TaskItemStatus status) =>
        Assert.Null(DemoDataSeeder.CompletedAtUtc(Seed(status, completedDaysAgo: 1), Thursday, Zagreb, ThursdayNowUtc));

    [Theory]
    [InlineData(-10, null, "2026-11-16T17:00:00")]    // rok prošao: na dan roka u 18:00
    [InlineData(-21, "14:00", "2026-11-05T12:00:00")] // rok s vremenom: sat prije roka (13:00)
    [InlineData(-3, "20:00", "2026-11-23T17:00:00")]  // rok kasnije od 19:00: i dalje 18:00
    [InlineData(-3, "18:30", "2026-11-23T16:30:00")]  // rok između 18:00 i 19:00: sat prije roka (17:30)
    [InlineData(-1, "00:30", "2026-11-24T23:00:00")]  // rok prije 01:00: ponoć istog dana
    [InlineData(0, "08:00", "2026-11-25T17:00:00")]   // rok danas ili kasnije: jučer u 18:00
    [InlineData(5, null, "2026-11-25T17:00:00")]
    [InlineData(null, null, "2026-11-25T17:00:00")]   // bez roka: jučer
    public void WithoutCompletedDaysAgo_CompletedOnDueDay_BeforeDeadline(
        int? dueInDays, string? dueTime, string expectedUtc) =>
        Assert.Equal(
            Utc(expectedUtc),
            DemoDataSeeder.CompletedAtUtc(
                Seed(dueInDays: dueInDays, dueTime: dueTime), Thursday, Zagreb, ThursdayNowUtc));

    [Fact]
    public void CompletedToday_IsSeedMoment_NeverInFuture() =>
        Assert.Equal(
            ThursdayNowUtc,
            DemoDataSeeder.CompletedAtUtc(Seed(completedDaysAgo: 0), Thursday, Zagreb, ThursdayNowUtc));

    [Fact]
    public void CompletedEarlierThisWeek_IsAt18Local() =>
        Assert.Equal(
            Utc("2026-11-24T17:00:00"), // utorak 18:00 u Zagrebu
            DemoDataSeeder.CompletedAtUtc(Seed(completedDaysAgo: 2), Thursday, Zagreb, ThursdayNowUtc));

    [Fact]
    public void BeforeMonday_MovesToMonday()
    {
        // Utorak 24. 11.: prije 2 dana bi bila nedjelja prošlog tjedna → ponedjeljak 23. 11. u 18:00.
        var tuesday = new DateOnly(2026, 11, 24);

        var completed = DemoDataSeeder.CompletedAtUtc(
            Seed(completedDaysAgo: 2), tuesday, Zagreb, Utc("2026-11-24T09:30:00"));

        Assert.Equal(Utc("2026-11-23T17:00:00"), completed);
    }

    [Fact]
    public void OnMonday_EverythingIsToday_AtSeedMoment()
    {
        var monday = new DateOnly(2026, 11, 23);
        var nowUtc = Utc("2026-11-23T07:15:00");

        Assert.Equal(nowUtc, DemoDataSeeder.CompletedAtUtc(Seed(completedDaysAgo: 2), monday, Zagreb, nowUtc));
    }

    [Fact]
    public void OnSunday_StaysInSameWeek()
    {
        var sunday = new DateOnly(2026, 11, 29);

        var completed = DemoDataSeeder.CompletedAtUtc(
            Seed(completedDaysAgo: 2), sunday, Zagreb, Utc("2026-11-29T11:00:00"));

        Assert.Equal(Utc("2026-11-27T17:00:00"), completed); // petak 18:00
    }

    [Fact]
    public void DemoTasks_CompletedThisWeek_CoverTodayProgressAndLateSubmission()
    {
        // Podaci za video (D40): završeni ovaj tjedan, jedan s rokom danas i jedan predan nakon roka.
        var thisWeek = DemoData.Tasks.Where(t => t.CompletedDaysAgo is not null).ToList();

        Assert.All(thisWeek, t => Assert.Equal(TaskItemStatus.Completed, t.Status));
        Assert.True(thisWeek.Count >= 3);
        Assert.Contains(thisWeek, t => t.DueInDays == 0 && t.CompletedDaysAgo == 0 && t.DueTime is null);
        Assert.Contains(thisWeek, t => t.DueInDays < -t.CompletedDaysAgo); // rok prije završetka = kasno
    }

    [Theory]
    [InlineData("2026-11-26T00:30")] // odmah iza ponoći
    [InlineData("2026-11-26T13:59")]
    [InlineData("2026-11-26T15:00")] // nakon roka kolokvija u 14:00
    [InlineData("2026-11-26T23:30")]
    [InlineData("2026-10-27T23:30")] // tjedan nakon prelaska na zimsko vrijeme
    [InlineData("2026-03-30T23:30")] // tjedan nakon prelaska na ljetno vrijeme
    [InlineData("2026-11-23T00:30")] // ponedjeljak: sve iz ovog tjedna pada na danas
    [InlineData("2026-11-29T23:30")] // nedjelja
    public void DemoTasks_OnTime_IsSameForAnySeedMoment(string seedLocal)
    {
        // „Predano na vrijeme“ (7.3) iz demo podataka ne smije ovisiti o satu pokretanja seeda:
        // kasni točno jedan (izvještaj predan nakon roka), svi ostali završeni s rokom su na vrijeme.
        var local = DateTime.Parse(seedLocal);
        var today = DateOnly.FromDateTime(local);
        var nowUtc = LocalTimeConverter.ToUtc(today, TimeOnly.FromDateTime(local), Zagreb);

        var completed = DemoData.Tasks
            .Where(t => t.Status == TaskItemStatus.Completed && t.DueInDays is not null)
            .Select(t => new DashboardRules.CompletedDeadline(
                today.AddDays(t.DueInDays!.Value),
                t.DueTime is null ? null : TimeOnly.Parse(t.DueTime),
                DemoDataSeeder.CompletedAtUtc(t, today, Zagreb, nowUtc)!.Value))
            .ToList();

        Assert.All(completed, c => Assert.True(c.CompletedAtUtc <= nowUtc)); // nikad u budućnosti
        Assert.All(completed, c => Assert.True(c.CompletedAtUtc > nowUtc.AddDays(-30))); // u prozoru od 30 dana
        var onTime = DashboardRules.OnTime(completed, Zagreb);
        Assert.Equal(completed.Count - 1, onTime.OnTime);
    }
}
