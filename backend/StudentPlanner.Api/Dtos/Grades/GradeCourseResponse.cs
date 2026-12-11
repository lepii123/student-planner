namespace StudentPlanner.Api.Dtos.Grades;

/// <summary>Kolegij u pregledu ocjena: ECTS, ocjena (null = nije ocijenjen) i je li položen (2–5).</summary>
public sealed record GradeCourseResponse(
    int CourseId,
    string Name,
    string? Abbreviation,
    string Color,
    int Ects,
    int? FinalGrade,
    bool Passed,
    int SemesterId,
    string SemesterName);
