using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Schedule;

/// <summary>Termin rasporeda u odgovorima API-ja.</summary>
public sealed record ScheduleSlotResponse(
    int Id,
    int CourseId,
    Weekday DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    ScheduleKind Kind,
    ScheduleRecurrence Recurrence,
    string? Location);
