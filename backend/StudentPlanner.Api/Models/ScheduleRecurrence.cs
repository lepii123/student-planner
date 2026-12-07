using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Models;

/// <summary>
/// Koliko se često termin ponavlja (PLAN 8.2). Parni/neparni tjedan je tjedan semestra (7.5):
/// 1. tjedan je onaj u kojem počinje semestar. Termine iz ovoga generira Faza 4.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<ScheduleRecurrence>))]
public enum ScheduleRecurrence
{
    /// <summary>Svaki tjedan.</summary>
    [JsonStringEnumMemberName("weekly")]
    Weekly,

    /// <summary>2., 4., 6. … tjedan semestra.</summary>
    [JsonStringEnumMemberName("evenWeeks")]
    EvenWeeks,

    /// <summary>1., 3., 5. … tjedan semestra.</summary>
    [JsonStringEnumMemberName("oddWeeks")]
    OddWeeks,
}
