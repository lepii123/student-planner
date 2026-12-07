namespace StudentPlanner.Api.Dtos.Courses;

/// <summary>Kolegij u odgovorima API-ja (bez UserId — korisnik ionako vidi samo svoje).</summary>
public sealed record CourseResponse(
    int Id,
    int SemesterId,
    string Name,
    string? Abbreviation,
    string Color,
    int Ects,
    int? FinalGrade,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
