using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>Pretvaranje zadatka u odgovor API-ja, s izračunima "kasni" i "hitno" (7.2).</summary>
public static class TaskMapping
{
    /// <summary>Redak popisa: zadatak + podaci kolegija + broj podzadataka (jedan SQL upit).</summary>
    public sealed record ListRow(TaskItem Task, string? CourseName, string? CourseColor, int SubtaskCount, int SubtasksDone);

    public static TaskListItemResponse ToListItem(ListRow row, DateTime nowLocal)
    {
        var task = row.Task;
        return new TaskListItemResponse(
            task.Id,
            task.CourseId,
            row.CourseName,
            row.CourseColor,
            task.Title,
            task.Type,
            task.Priority,
            task.Status,
            task.DueDate,
            task.DueTime,
            task.EstimatedMinutes,
            task.CompletedAtUtc,
            TaskRules.IsOverdue(task, nowLocal),
            TaskRules.IsUrgent(task, nowLocal),
            row.SubtaskCount,
            row.SubtasksDone,
            task.CreatedAtUtc,
            task.UpdatedAtUtc);
    }

    /// <summary>Detalj; očekuje učitane Course i Subtasks.</summary>
    public static TaskResponse ToResponse(TaskItem task, DateTime nowLocal) => new(
        task.Id,
        task.CourseId,
        task.Course?.Name,
        task.Course?.Color,
        task.Title,
        task.Description,
        task.Type,
        task.Priority,
        task.Status,
        task.DueDate,
        task.DueTime,
        task.EstimatedMinutes,
        task.CompletedAtUtc,
        TaskRules.IsOverdue(task, nowLocal),
        TaskRules.IsUrgent(task, nowLocal),
        task.Subtasks.OrderBy(s => s.Order).ThenBy(s => s.Id).Select(ToResponse).ToList(),
        task.CreatedAtUtc,
        task.UpdatedAtUtc);

    public static SubtaskResponse ToResponse(Subtask subtask) =>
        new(subtask.Id, subtask.TaskItemId, subtask.Title, subtask.IsDone, subtask.Order);
}
