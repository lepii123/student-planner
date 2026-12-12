namespace StudentPlanner.Api.Models;

/// <summary>
/// Životni ciklus obavijesti (PLAN 8.2). Studenti vide samo Published. Dopušteni prijelazi:
/// Draft → Published, Published → Withdrawn, Withdrawn → Published (D49).
/// </summary>
public enum AnnouncementStatus
{
    Draft,
    Published,
    Withdrawn,
}
