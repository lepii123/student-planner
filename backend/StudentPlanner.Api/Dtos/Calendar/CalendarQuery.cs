using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Calendar;

/// <summary>
/// Upit GET /calendar?from=2026-12-01&amp;to=2026-12-08: lokalni datumi u zoni korisnika, "to" nije
/// uključen (kao što šalje FullCalendar). Raspon i godine provjerava servis (400 uz From / To, D43).
/// </summary>
public sealed class CalendarQuery
{
    [Required]
    public DateOnly? From { get; init; }

    [Required]
    public DateOnly? To { get; init; }
}
