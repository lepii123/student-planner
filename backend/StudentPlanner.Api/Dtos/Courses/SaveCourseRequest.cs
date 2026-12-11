using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Courses;

/// <summary>
/// Tijelo POST /courses i PUT /courses/{id}. SemesterId mora biti semestar istog korisnika
/// (provjerava servis, 400 uz polje SemesterId). Konačna ocjena se mijenja zasebno (PUT /courses/{id}/grade, D47).
/// </summary>
public sealed record SaveCourseRequest(
    [Required, StringLength(100)] string Name,
    [StringLength(10)] string? Abbreviation,
    [Required, RegularExpression(CourseColor.Pattern, ErrorMessage = CourseColor.ErrorMessage)] string Color,
    [Required, Range(1, 30)] int? Ects,
    [Required] int? SemesterId);
