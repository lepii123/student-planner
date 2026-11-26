using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Semesters;

/// <summary>
/// Tijelo POST /semesters i PUT /semesters/{id}. Datumi su lokalni ("2026-10-01").
/// Pravila EndDate &gt; StartDate i trajanje 12–18 tjedana provjerava servis (400 uz polje EndDate).
/// Naziv slaže frontend ("Zimski semestar 2026./2027.") ili ga korisnik upiše uz "Drugo" (D29).
/// </summary>
public sealed record SaveSemesterRequest(
    [Required, StringLength(100)] string Name,
    [Required] DateOnly? StartDate,
    [Required] DateOnly? EndDate);
