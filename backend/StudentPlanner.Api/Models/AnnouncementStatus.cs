using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Models;

/// <summary>
/// Životni ciklus obavijesti (PLAN 8.2). Studenti vide samo Published. Dopušteni prijelazi:
/// Draft → Published, Published → Withdrawn, Withdrawn → Published (D49).
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<AnnouncementStatus>))]
public enum AnnouncementStatus
{
    [JsonStringEnumMemberName("draft")]
    Draft,

    [JsonStringEnumMemberName("published")]
    Published,

    [JsonStringEnumMemberName("withdrawn")]
    Withdrawn,
}
