using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Tasks;

namespace StudentPlanner.Tests.Integration;

/// <summary>/api/v1/tasks/{id}/subtasks: dodavanje, izmjena, brisanje i ograničenja (PLAN 9.2, 9.3).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class SubtaskEndpointsTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Create_Returns201AtEndOfList_WithWorkingLocation()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(subtasks: [new("Prvi"), new("Drugi")]));

        var response = await client.PostAsJsonAsync(TaskApi.SubtasksUrl(task.Id), new SaveSubtaskRequest("  Treći "));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<SubtaskResponse>())!;
        Assert.Equal(("Treći", false, 3, task.Id), (created.Title, created.IsDone, created.Order, created.TaskId));
        var viaLocation = await client.GetFromJsonAsync<SubtaskResponse>(response.Headers.Location);
        Assert.Equal(created, viaLocation);
        Assert.Equal(["Prvi", "Drugi", "Treći"], (await TaskApi.GetAsync(client, task.Id)).Subtasks.Select(s => s.Title));
    }

    [Fact]
    public async Task Update_ChangesTitleAndDone_AndTouchesTask()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(subtasks: [new("Napisati uvod")]));
        var subtask = task.Subtasks.Single();

        var response = await client.PutAsJsonAsync(TaskApi.SubtaskUrl(task.Id, subtask.Id),
            new SaveSubtaskRequest("Napisati uvod i zaključak", true));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await TaskApi.GetAsync(client, task.Id);
        Assert.Equal([("Napisati uvod i zaključak", true)], updated.Subtasks.Select(s => (s.Title, s.IsDone)));
        Assert.True(updated.UpdatedAtUtc > task.UpdatedAtUtc); // podzadatak je dio zadatka
    }

    [Fact]
    public async Task Delete_Returns204_AndKeepsOthers()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(subtasks: [new("A"), new("B")]));

        var response = await client.DeleteAsync(TaskApi.SubtaskUrl(task.Id, task.Subtasks[0].Id));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(["B"], (await TaskApi.GetAsync(client, task.Id)).Subtasks.Select(s => s.Title));
    }

    [Fact]
    public async Task Create_EmptyTitle_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);

        var response = await client.PostAsJsonAsync(TaskApi.SubtasksUrl(task.Id), new SaveSubtaskRequest(""));

        Assert.Equal(["Title"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Create_WhenTaskHas50_Returns409()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var fifty = Enumerable.Range(1, 50).Select(i => new SaveSubtaskRequest($"Korak {i}")).ToList();
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(subtasks: fifty));

        var response = await client.PostAsJsonAsync(TaskApi.SubtasksUrl(task.Id), new SaveSubtaskRequest("Previše"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(50, (await TaskApi.GetAsync(client, task.Id)).Subtasks.Count);
    }

    [Fact]
    public async Task SubtaskOfAnotherTask_IsNotFoundUnderWrongTaskUrl()
    {
        // Oba zadatka su njegova, ali podzadatak pripada samo jednom: URL mora odgovarati zadatku.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(subtasks: [new("Korak")]));
        var otherTask = await TaskApi.CreateAsync(client);
        var wrongUrl = TaskApi.SubtaskUrl(otherTask.Id, task.Subtasks[0].Id);

        var responses = new[]
        {
            await client.GetAsync(wrongUrl),
            await client.PutAsJsonAsync(wrongUrl, new SaveSubtaskRequest("Premješteno", true)),
            await client.DeleteAsync(wrongUrl),
        };

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal([("Korak", false)], (await TaskApi.GetAsync(client, task.Id)).Subtasks.Select(s => (s.Title, s.IsDone)));
        Assert.Empty((await TaskApi.GetAsync(client, otherTask.Id)).Subtasks);
    }
}
