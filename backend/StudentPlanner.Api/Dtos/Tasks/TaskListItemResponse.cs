using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Tasks;

/// <summary>
/// Zadatak u popisu GET /tasks: bez opisa i podzadataka (samo njihov broj). IsOverdue i IsUrgent
/// računa server prema 7.2, da frontend i dashboard ne ponavljaju pravila.
/// </summary>
public sealed record TaskListItemResponse(
    int Id,
    int? CourseId,
    string? CourseName,
    string? CourseColor,
    string Title,
    TaskType Type,
    TaskPriority Priority,
    TaskItemStatus Status,
    DateOnly? DueDate,
    TimeOnly? DueTime,
    int? EstimatedMinutes,
    DateTime? CompletedAtUtc,
    bool IsOverdue,
    bool IsUrgent,
    int SubtaskCount,
    int SubtasksDone,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
