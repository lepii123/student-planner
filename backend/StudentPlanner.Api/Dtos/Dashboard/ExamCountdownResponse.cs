using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Dashboard;

/// <summary>
/// Ispit u odbrojavanju (7.4). Tekst „za 6 dana“ slaže frontend iz DueDate, kao na popisu zadataka (D39).
/// </summary>
public sealed record ExamCountdownResponse(
    int TaskId,
    string Title,
    TaskType Type,
    string? CourseName,
    string? CourseColor,
    DateOnly DueDate,
    TimeOnly? DueTime,
    int? EstimatedMinutes);
