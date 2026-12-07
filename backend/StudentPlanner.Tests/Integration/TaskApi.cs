using System.Net.Http.Json;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za zadatke u testovima (pozivi kroz API, kao frontend).</summary>
public static class TaskApi
{
    public const string Url = "/api/v1/tasks";

    /// <summary>
    /// Današnji datum u zoni testnih korisnika (Europe/Zagreb). Testovi "hitno"/"kasni" koriste
    /// datume s velikim razmakom (−5, +30 dana), pa ne ovise o satu pokretanja.
    /// </summary>
    public static DateOnly Today() => DateOnly.FromDateTime(
        TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Europe/Zagreb")).DateTime);

    public static CreateTaskRequest Request(
        string title = "Seminar iz web programiranja",
        TaskType type = TaskType.Seminar,
        TaskPriority priority = TaskPriority.Medium,
        int? courseId = null,
        DateOnly? dueDate = null,
        TimeOnly? dueTime = null,
        string? description = null,
        int? estimatedMinutes = null,
        List<SaveSubtaskRequest>? subtasks = null) => new()
    {
        Title = title,
        Type = type,
        Priority = priority,
        CourseId = courseId,
        DueDate = dueDate,
        DueTime = dueTime,
        Description = description,
        EstimatedMinutes = estimatedMinutes,
        Subtasks = subtasks,
    };

    public static async Task<TaskResponse> CreateAsync(HttpClient client, CreateTaskRequest? request = null)
    {
        var response = await client.PostAsJsonAsync(Url, request ?? Request());
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TaskResponse>())!;
    }

    public static async Task<TaskResponse> GetAsync(HttpClient client, int id) =>
        (await client.GetFromJsonAsync<TaskResponse>($"{Url}/{id}"))!;

    /// <summary>Popis s upitom, npr. "?status=todo&amp;urgent=true".</summary>
    public static async Task<PagedResponse<TaskListItemResponse>> ListAsync(HttpClient client, string query = "") =>
        (await client.GetFromJsonAsync<PagedResponse<TaskListItemResponse>>(Url + query))!;

    public static Task<HttpResponseMessage> ChangeStatusAsync(HttpClient client, int id, TaskItemStatus status) =>
        client.PatchAsJsonAsync($"{Url}/{id}/status", new ChangeTaskStatusRequest(status));

    public static string SubtasksUrl(int taskId) => $"{Url}/{taskId}/subtasks";

    public static string SubtaskUrl(int taskId, int subtaskId) => $"{SubtasksUrl(taskId)}/{subtaskId}";
}
