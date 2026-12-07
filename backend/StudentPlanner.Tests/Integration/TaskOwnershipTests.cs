using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Vlasništvo zadataka (PLAN 10.4, 8.4): student B ne vidi i ne mijenja zadatke ni podzadatke
/// studenta A (404), ne može vezati zadatak uz A-ov kolegij (400 uz CourseId), a polja koja
/// postavlja server ne mogu se podmetnuti (mass assignment).
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class TaskOwnershipTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task OtherUser_GetsNotFoundOnEveryEndpoint_AndCannotChangeAnything()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(ownerClient, TaskApi.Request(subtasks: [new("Korak")]));
        var subtask = task.Subtasks.Single();
        var url = $"{TaskApi.Url}/{task.Id}";

        var responses = new[]
        {
            await otherClient.GetAsync(url),
            await otherClient.PutAsJsonAsync(url, TaskApi.Request("Preuzeto")),
            await TaskApi.ChangeStatusAsync(otherClient, task.Id, TaskItemStatus.Completed),
            await otherClient.DeleteAsync(url),
            await otherClient.PostAsJsonAsync(TaskApi.SubtasksUrl(task.Id), new SaveSubtaskRequest("Podmetnuto")),
            await otherClient.GetAsync(TaskApi.SubtaskUrl(task.Id, subtask.Id)),
            await otherClient.PutAsJsonAsync(TaskApi.SubtaskUrl(task.Id, subtask.Id), new SaveSubtaskRequest("X", true)),
            await otherClient.DeleteAsync(TaskApi.SubtaskUrl(task.Id, subtask.Id)),
        };

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        var unchanged = await TaskApi.GetAsync(ownerClient, task.Id);
        Assert.Equal(task.Title, unchanged.Title);
        Assert.Equal(TaskItemStatus.Todo, unchanged.Status);
        Assert.Equal([("Korak", false)], unchanged.Subtasks.Select(s => (s.Title, s.IsDone)));
        Assert.Empty((await TaskApi.ListAsync(otherClient)).Items);
    }

    [Fact]
    public async Task CannotUseOtherUsersCourse_OnCreateOrUpdate()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var ownerCourseId = await ScheduleApi.NewCourseAsync(ownerClient);
        var otherTask = await TaskApi.CreateAsync(otherClient);

        var create = await otherClient.PostAsJsonAsync(TaskApi.Url, TaskApi.Request(courseId: ownerCourseId));
        var update = await otherClient.PutAsJsonAsync($"{TaskApi.Url}/{otherTask.Id}", TaskApi.Request(courseId: ownerCourseId));

        Assert.Equal(["CourseId"], (await ProblemAssert.ValidationErrorsAsync(create)).Keys);
        Assert.Equal(["CourseId"], (await ProblemAssert.ValidationErrorsAsync(update)).Keys);
        Assert.Null((await TaskApi.GetAsync(otherClient, otherTask.Id)).CourseId);
    }

    [Fact]
    public async Task List_FilterByOtherUsersCourse_ShowsNothing()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var ownerCourseId = await ScheduleApi.NewCourseAsync(ownerClient);
        await TaskApi.CreateAsync(ownerClient, TaskApi.Request(courseId: ownerCourseId));

        Assert.Empty((await TaskApi.ListAsync(otherClient, $"?courseId={ownerCourseId}")).Items);
    }

    [Fact]
    public async Task Create_WithServerControlledFields_IsRejectedBySchema()
    {
        // POST: shema ima additionalProperties: false, pa se podmetanje odbija s 400 (D38).
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(TaskApi.Url, new
        {
            title = "Zadaća",
            type = "assignment",
            priority = "low",
            status = "completed",
            completedAtUtc = "2020-01-01T00:00:00Z",
            userId = "neki-drugi-korisnik",
            id = 424242,
        });

        Assert.Equal(["CompletedAtUtc", "Id", "Status", "UserId"],
            (await ProblemAssert.ValidationErrorsAsync(response)).Keys.Order());
        Assert.Equal(0, (await TaskApi.ListAsync(client)).TotalCount);
    }

    [Fact]
    public async Task Update_IgnoresServerControlledFields()
    {
        // PUT nema shemu: DTO ta polja nema, pa se tiho preskaču (mass assignment ne prolazi).
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);

        var response = await client.PutAsJsonAsync($"{TaskApi.Url}/{task.Id}", new
        {
            title = "Zadaća",
            type = "assignment",
            priority = "low",
            status = "completed",                         // status samo kroz PATCH (D14)
            completedAtUtc = "2020-01-01T00:00:00Z",
            userId = "neki-drugi-korisnik",
            id = 424242,
        });

        response.EnsureSuccessStatusCode();
        var updated = await TaskApi.GetAsync(client, task.Id);
        Assert.Equal(TaskItemStatus.Todo, updated.Status);
        Assert.Null(updated.CompletedAtUtc);
        Assert.Equal(task.Id, updated.Id);
    }
}
