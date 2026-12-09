using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Events;

/// <summary>Vlastiti događaj u odgovorima API-ja; vremena su UTC (s "Z"), na minutu.</summary>
public sealed record EventResponse(
    int Id,
    int? CourseId,
    string? CourseName,
    string? CourseColor,
    string Title,
    string? Description,
    EventCategory Category,
    DateTime StartAtUtc,
    DateTime EndAtUtc,
    string? Location,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
