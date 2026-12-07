using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>/api/v1/tasks: CRUD, oblik JSON-a i validacija (PLAN 8.1, 9.2, 9.3).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class TaskEndpointsTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Create_Returns201WithLocationAndData()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var due = TaskApi.Today().AddDays(30);

        var response = await client.PostAsJsonAsync(TaskApi.Url, TaskApi.Request(
            "  Kolokvij iz baza ", TaskType.Colloquium, TaskPriority.High, courseId, due, new TimeOnly(9, 15),
            " Gradivo: SQL i normalizacija ", 480));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var task = (await response.Content.ReadFromJsonAsync<TaskResponse>())!;
        Assert.Equal($"{TaskApi.Url}/{task.Id}", response.Headers.Location?.AbsolutePath);
        Assert.Equal("Kolokvij iz baza", task.Title);                     // obrezano
        Assert.Equal("Gradivo: SQL i normalizacija", task.Description);
        Assert.Equal(TaskType.Colloquium, task.Type);
        Assert.Equal(TaskPriority.High, task.Priority);
        Assert.Equal(TaskItemStatus.Todo, task.Status);                    // novi je uvijek todo
        Assert.Equal(courseId, task.CourseId);
        Assert.Equal("Baze podataka", task.CourseName);                    // podaci kolegija za karticu
        Assert.Equal("#6C5DD3", task.CourseColor);
        Assert.Equal(due, task.DueDate);
        Assert.Equal(new TimeOnly(9, 15), task.DueTime);
        Assert.Equal(480, task.EstimatedMinutes);
        Assert.Null(task.CompletedAtUtc);
        Assert.False(task.IsOverdue);
        Assert.False(task.IsUrgent);
    }

    [Fact]
    public async Task Create_WithSubtasks_KeepsTheirOrder()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var task = await TaskApi.CreateAsync(client, TaskApi.Request(subtasks:
            [new("Pročitati upute"), new(" Napisati uvod ", IsDone: true), new("Predati")]));

        Assert.Equal(["Pročitati upute", "Napisati uvod", "Predati"], task.Subtasks.Select(s => s.Title));
        Assert.Equal([1, 2, 3], task.Subtasks.Select(s => s.Order));
        Assert.Equal([false, true, false], task.Subtasks.Select(s => s.IsDone));
    }

    [Fact]
    public async Task Json_UsesReadableEnumsAndLocalDueDate()
    {
        // D33: enumi kao tekst; 7.1: rok je lokalni datum i vrijeme, bez zone.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(
            type: TaskType.Exam, priority: TaskPriority.Urgent, dueDate: new DateOnly(2031, 1, 20), dueTime: new TimeOnly(10, 0)));
        await TaskApi.ChangeStatusAsync(client, task.Id, TaskItemStatus.InProgress);

        var json = await client.GetStringAsync($"{TaskApi.Url}/{task.Id}");

        Assert.Contains("\"type\":\"exam\"", json);
        Assert.Contains("\"priority\":\"urgent\"", json);
        Assert.Contains("\"status\":\"inProgress\"", json);
        Assert.Contains("\"dueDate\":\"2031-01-20\"", json);
        Assert.Contains("\"dueTime\":\"10:00:00\"", json);
    }

    [Fact]
    public async Task Update_ChangesFields_ButNotStatusOrSubtasks()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(courseId: courseId, subtasks: [new("Korak 1")]));
        await TaskApi.ChangeStatusAsync(client, task.Id, TaskItemStatus.InProgress);

        var response = await client.PutAsJsonAsync($"{TaskApi.Url}/{task.Id}", TaskApi.Request(
            "Projekt (izmijenjen)", TaskType.Project, TaskPriority.Low, courseId: null, dueDate: new DateOnly(2031, 2, 1)));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await TaskApi.GetAsync(client, task.Id);
        Assert.Equal("Projekt (izmijenjen)", updated.Title);
        Assert.Equal(TaskType.Project, updated.Type);
        Assert.Null(updated.CourseId);                              // kolegij se može maknuti
        Assert.Null(updated.CourseName);
        Assert.Equal(new DateOnly(2031, 2, 1), updated.DueDate);
        Assert.Equal(TaskItemStatus.InProgress, updated.Status);    // PUT ne mijenja status (D14)
        Assert.Single(updated.Subtasks);                            // ni podzadatke
        Assert.True(updated.UpdatedAtUtc > task.UpdatedAtUtc);
    }

    [Fact]
    public async Task Delete_Returns204_ThenGetReturns404()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);

        var delete = await client.DeleteAsync($"{TaskApi.Url}/{task.Id}");
        var get = await client.GetAsync($"{TaskApi.Url}/{task.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutRequiredFields_Returns400ForEach()
    {
        // Izostavljena vrsta ili prioritet ne smiju tiho postati prva vrijednost enuma.
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(TaskApi.Url, new { description = "Bez naslova" });

        Assert.Equal(["Priority", "Title", "Type"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys.Order());
    }

    [Theory]
    [InlineData(201, null, 0, "Title")]
    [InlineData(10, 2001, 0, "Description")]
    [InlineData(10, null, 10001, "EstimatedMinutes")]
    [InlineData(10, null, -5, "EstimatedMinutes")]
    public async Task Create_ValueOutOfRange_Returns400WithThatField(
        int titleLength, int? descriptionLength, int estimatedMinutes, string field)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(TaskApi.Url, TaskApi.Request(
            new string('x', titleLength),
            description: descriptionLength is null ? null : new string('x', descriptionLength.Value),
            estimatedMinutes: estimatedMinutes == 0 ? null : estimatedMinutes));

        Assert.Equal([field], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Create_DueTimeWithoutDate_Returns400WithDueTimeError()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(TaskApi.Url, TaskApi.Request(dueTime: new TimeOnly(10, 0)));

        Assert.Equal(["DueTime"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Update_DueTimeWithoutDate_Returns400_AndChangesNothing()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client, TaskApi.Request(dueDate: new DateOnly(2031, 1, 20)));

        var response = await client.PutAsJsonAsync($"{TaskApi.Url}/{task.Id}", TaskApi.Request(dueTime: new TimeOnly(10, 0)));

        Assert.Equal(["DueTime"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
        Assert.Equal(new DateOnly(2031, 1, 20), (await TaskApi.GetAsync(client, task.Id)).DueDate);
    }

    [Fact]
    public async Task DueTime_IsStoredToTheMinute_EvenJustBeforeMidnight()
    {
        // MySQL TIME zaokružuje dijelove sekunde: 23:59:59.9 bi postalo 24:00:00, koje se ne može
        // pročitati, pa bi svaki GET /tasks tog korisnika vraćao 500. Spremamo na minutu (D37).
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);

        var response = await client.PutAsJsonAsync($"{TaskApi.Url}/{task.Id}", new
        {
            title = "Predaja",
            type = "assignment",
            priority = "high",
            dueDate = "2031-01-20",
            dueTime = "23:59:59.9",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new TimeOnly(23, 59), (await TaskApi.GetAsync(client, task.Id)).DueTime);
        Assert.Equal(new TimeOnly(23, 59), (await TaskApi.ListAsync(client)).Items.Single().DueTime);
    }

    [Fact]
    public async Task Create_NonExistingCourseAndTimeWithoutDate_ReturnsBothErrors()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsJsonAsync(TaskApi.Url,
            TaskApi.Request(courseId: 999999, dueTime: new TimeOnly(10, 0)));

        Assert.Equal(["CourseId", "DueTime"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys.Order());
    }

    [Fact]
    public async Task Create_TooManyOrInvalidSubtasks_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var tooMany = Enumerable.Range(1, 51).Select(i => new SaveSubtaskRequest($"Korak {i}")).ToList();

        var tooManyResponse = await client.PostAsJsonAsync(TaskApi.Url, TaskApi.Request(subtasks: tooMany));
        var emptyTitleResponse = await client.PostAsJsonAsync(TaskApi.Url, TaskApi.Request(subtasks: [new("")]));

        Assert.Equal(["Subtasks"], (await ProblemAssert.ValidationErrorsAsync(tooManyResponse)).Keys);
        Assert.Equal(["Subtasks[0].Title"], (await ProblemAssert.ValidationErrorsAsync(emptyTitleResponse)).Keys);
    }

    [Fact]
    public async Task Update_Invalid_Returns400_AndChangesNothing()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);

        var response = await client.PutAsJsonAsync($"{TaskApi.Url}/{task.Id}", TaskApi.Request(title: ""));

        Assert.Equal(["Title"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
        Assert.Equal(task.Title, (await TaskApi.GetAsync(client, task.Id)).Title);
    }

    [Fact]
    public async Task List_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(TaskApi.Url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
