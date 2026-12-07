using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Tasks;

/// <summary>Detalj zadatka (GET/POST/PUT/PATCH): sva polja, izračuni iz 7.2 i podzadaci po redu.</summary>
public sealed record TaskResponse(
    int Id,
    int? CourseId,
    string? CourseName,
    string? CourseColor,
    string Title,
    string? Description,
    TaskType Type,
    TaskPriority Priority,
    TaskItemStatus Status,
    DateOnly? DueDate,
    TimeOnly? DueTime,
    int? EstimatedMinutes,
    DateTime? CompletedAtUtc,
    bool IsOverdue,
    bool IsUrgent,
    IReadOnlyList<SubtaskResponse> Subtasks,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
