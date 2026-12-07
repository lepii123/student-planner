using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>PATCH /tasks/{id}/status i izračuni "kasni"/"hitno" u odgovoru (PLAN 7.2, D14, D15).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class TaskStatusTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Complete_SetsCompletedAt_ReopenClearsIt()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);

        var completed = await (await TaskApi.ChangeStatusAsync(client, task.Id, TaskItemStatus.Completed))
            .Content.ReadFromJsonAsync<TaskResponse>();
        var reopened = await (await TaskApi.ChangeStatusAsync(client, task.Id, TaskItemStatus.Todo))
            .Content.ReadFromJsonAsync<TaskResponse>();

        Assert.Equal(TaskItemStatus.Completed, completed!.Status);
        Assert.NotNull(completed.CompletedAtUtc);
        Assert.InRange(completed.CompletedAtUtc.Value, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(1));
        Assert.Equal(TaskItemStatus.Todo, reopened!.Status);
        Assert.Null(reopened.CompletedAtUtc);
    }

    [Fact]
    public async Task CompletingTwice_KeepsFirstCompletedAt()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);
        await TaskApi.ChangeStatusAsync(client, task.Id, TaskItemStatus.Completed);
        var first = (await TaskApi.GetAsync(client, task.Id)).CompletedAtUtc;

        await TaskApi.ChangeStatusAsync(client, task.Id, TaskItemStatus.Completed);

        Assert.Equal(first, (await TaskApi.GetAsync(client, task.Id)).CompletedAtUtc);
    }

    [Fact]
    public async Task Cancel_DoesNotSetCompletedAt()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);

        await TaskApi.ChangeStatusAsync(client, task.Id, TaskItemStatus.Cancelled);

        var cancelled = await TaskApi.GetAsync(client, task.Id);
        Assert.Equal(TaskItemStatus.Cancelled, cancelled.Status);
        Assert.Null(cancelled.CompletedAtUtc);
    }

    [Fact]
    public async Task OverdueTask_IsOverdueAndUrgent_UntilCompleted()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(dueDate: TaskApi.Today().AddDays(-5)));

        Assert.True(task.IsOverdue);
        Assert.True(task.IsUrgent);

        await TaskApi.ChangeStatusAsync(client, task.Id, TaskItemStatus.Completed);
        var completed = await TaskApi.GetAsync(client, task.Id);

        Assert.False(completed.IsOverdue);   // završen zadatak više ne kasni (7.2)
        Assert.False(completed.IsUrgent);
    }

    [Fact]
    public async Task ChangeStatus_WithoutOrUnknownStatus_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);
        var url = $"{TaskApi.Url}/{task.Id}/status";

        var missing = await client.PatchAsJsonAsync(url, new { });
        var unknown = await client.PatchAsJsonAsync(url, new { status = "overdue" }); // "kasni" nije status

        Assert.Equal(["Status"], (await ProblemAssert.ValidationErrorsAsync(missing)).Keys);
        Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
        Assert.Equal(TaskItemStatus.Todo, (await TaskApi.GetAsync(client, task.Id)).Status);
    }
}
