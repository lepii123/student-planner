using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Vlasništvo (PLAN 10.4, 8.4): dashboard studenta B ne broji ništa od studenta A.</summary>
[Collection(IntegrationCollection.Name)]
public sealed class DashboardOwnershipTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task OtherUser_SeesNoneOfOwnersData()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var today = SemesterApi.TodayInZagreb();
        await SemesterApi.CreateAsync(ownerClient);
        await TaskApi.CreateAsync(ownerClient, TaskApi.Request("Hitan", dueDate: today));
        await TaskApi.CreateAsync(ownerClient, TaskApi.Request("Ispit", TaskType.Exam, dueDate: today.AddDays(5)));
        var done = await TaskApi.CreateAsync(ownerClient, TaskApi.Request("Gotov", dueDate: today));
        await TaskApi.ChangeStatusAsync(ownerClient, done.Id, TaskItemStatus.Completed);
        await EventApi.CreateAsync(ownerClient, EventApi.Request(
            start: DashboardApi.TodayAtUtc(12), end: DashboardApi.TodayAtUtc(13)));

        var owner = await DashboardApi.GetAsync(ownerClient);
        var other = await DashboardApi.GetAsync(otherClient);

        Assert.True(owner.HasSemesters);
        Assert.Equal(1, owner.Urgent.TotalCount);
        Assert.Single(owner.Exams);
        Assert.Equal(1, owner.OnTime.Completed);
        Assert.Equal((1, 2), (owner.Today.Completed, owner.Today.Total));
        Assert.Equal(1, owner.Week.Sum(day => day.Completed));
        Assert.Equal(3, owner.Schedule.Count);                              // dva roka danas i događaj

        Assert.False(other.HasSemesters);
        Assert.Equal(0, other.Urgent.TotalCount);
        Assert.Empty(other.Exams);
        Assert.Equal((0, 0), (other.Today.Completed, other.Today.Total));
        Assert.All(other.Week, day => Assert.Equal(0, day.Completed));
        Assert.Null(other.OnTime.Percent);
        Assert.Empty(other.Schedule);
    }
}
