using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Models;

/// <summary>
/// Kategorija vlastitog događaja (PLAN 8.2). Određuje boju u kalendaru (6.1). U JSON-u je tekst,
/// npr. "sportHealth" (D33).
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<EventCategory>))]
public enum EventCategory
{
    /// <summary>Fakultet (npr. konzultacije, demonstrature).</summary>
    [JsonStringEnumMemberName("university")]
    University,

    /// <summary>Učenje.</summary>
    [JsonStringEnumMemberName("study")]
    Study,

    /// <summary>Posao.</summary>
    [JsonStringEnumMemberName("work")]
    Work,

    /// <summary>Sport i zdravlje.</summary>
    [JsonStringEnumMemberName("sportHealth")]
    SportHealth,

    /// <summary>Druženje.</summary>
    [JsonStringEnumMemberName("social")]
    Social,

    /// <summary>Obitelj.</summary>
    [JsonStringEnumMemberName("family")]
    Family,

    /// <summary>Osobno.</summary>
    [JsonStringEnumMemberName("personal")]
    Personal,

    /// <summary>Odmor.</summary>
    [JsonStringEnumMemberName("rest")]
    Rest,

    /// <summary>Ostalo.</summary>
    [JsonStringEnumMemberName("other")]
    Other,
}
