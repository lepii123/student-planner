using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Semesters;

/// <summary>
/// Semestar u odgovorima API-ja (bez UserId — korisnik ionako vidi samo svoje).
/// Status se računa pri svakom odgovoru iz datuma i današnjeg dana korisnika (D32).
/// </summary>
public sealed record SemesterResponse(
    int Id,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    SemesterStatus Status,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
