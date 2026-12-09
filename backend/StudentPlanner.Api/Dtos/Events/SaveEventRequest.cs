using System.ComponentModel.DataAnnotations;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Events;

/// <summary>
/// Tijelo POST /events i PUT /events/{id}. Početak i kraj su trenuci s oznakom zone
/// ("2026-12-10T17:00:00Z" ili "…+01:00"); vrijeme bez oznake je 400 (D42). Ostala pravila
/// (raspon, trajanje, kolegij korisnika) provjerava servis (EventRules).
/// </summary>
/// <remarks>
/// Polja su nullable uz [Required] da izostavljeno polje bude 400, a ne tiho 0001-01-01 ili
/// kategorija "university". [EnumDataType] odbija broj izvan enuma (npr. "category": 42).
/// </remarks>
public sealed record SaveEventRequest(
    [Required, StringLength(200)] string Title,
    [StringLength(2000)] string? Description,
    [Required, EnumDataType(typeof(EventCategory))] EventCategory? Category,
    [Required] DateTime? StartAtUtc,
    [Required] DateTime? EndAtUtc,
    int? CourseId,
    [StringLength(100)] string? Location);
