using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Models;

/// <summary>Vrsta termina rasporeda (PLAN 8.2). U JSON-u je tekst, npr. "lecture" (D33).</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ScheduleKind>))]
public enum ScheduleKind
{
    /// <summary>Predavanje.</summary>
    [JsonStringEnumMemberName("lecture")]
    Lecture,

    /// <summary>Vježbe (auditorne).</summary>
    [JsonStringEnumMemberName("exercise")]
    Exercise,

    [JsonStringEnumMemberName("seminar")]
    Seminar,

    /// <summary>Laboratorijske vježbe.</summary>
    [JsonStringEnumMemberName("lab")]
    Lab,
}
