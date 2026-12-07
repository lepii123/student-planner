using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Models;

/// <summary>Prioritet zadatka (PLAN 8.2). Urgent čini zadatak hitnim i bez roka (7.2).</summary>
[JsonConverter(typeof(JsonStringEnumConverter<TaskPriority>))]
public enum TaskPriority
{
    [JsonStringEnumMemberName("low")]
    Low,

    [JsonStringEnumMemberName("medium")]
    Medium,

    [JsonStringEnumMemberName("high")]
    High,

    [JsonStringEnumMemberName("urgent")]
    Urgent,
}
