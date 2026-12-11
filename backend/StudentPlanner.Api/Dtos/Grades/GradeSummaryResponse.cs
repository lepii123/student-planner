namespace StudentPlanner.Api.Dtos.Grades;

/// <summary>
/// Odgovor GET /grades/summary (7.7, D47): za jedan semestar ili ukupno (SemesterId null).
/// Average je težinski prosjek položenih na dvije decimale, null dok nema nijednog položenog.
/// </summary>
public sealed record GradeSummaryResponse(
    int? SemesterId,
    decimal? Average,
    int EarnedEcts,
    int EnrolledEcts,
    int PassedCount,
    IReadOnlyList<GradeCourseResponse> Courses);
