using System.ComponentModel.DataAnnotations;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Schedule;

/// <summary>
/// Tijelo POST /courses/{id}/schedule i PUT /courses/{id}/schedule/{slotId}. Vremena su lokalna
/// ("10:15:00"); EndTime > StartTime provjerava servis (400 uz EndTime). Kolegij dolazi iz URL-a.
/// </summary>
/// <remarks>
/// Polja su nullable uz [Required] da izostavljeno polje bude 400, a ne tiho "ponedjeljak 00:00".
/// [EnumDataType] odbija broj izvan enuma (npr. "dayOfWeek": 9), koji bi JSON inače propustio.
/// </remarks>
public sealed record SaveScheduleSlotRequest(
    [Required, EnumDataType(typeof(Weekday))] Weekday? DayOfWeek,
    [Required] TimeOnly? StartTime,
    [Required] TimeOnly? EndTime,
    [Required, EnumDataType(typeof(ScheduleKind))] ScheduleKind? Kind,
    [Required, EnumDataType(typeof(ScheduleRecurrence))] ScheduleRecurrence? Recurrence,
    [StringLength(100)] string? Location);
