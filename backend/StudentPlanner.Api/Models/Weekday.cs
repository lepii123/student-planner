using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Models;

/// <summary>
/// Dan u tjednu za termin rasporeda (PLAN 8.1, D36). Vlastiti enum umjesto System.DayOfWeek jer
/// tjedan počinje ponedjeljkom (ISO: Monday = 1 … Sunday = 7), pa poredak po vrijednosti odgovara
/// prikazu, a u JSON-u je tekst ("monday"), kao i ostali enumi (D33).
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<Weekday>))]
public enum Weekday
{
    [JsonStringEnumMemberName("monday")]
    Monday = 1,

    [JsonStringEnumMemberName("tuesday")]
    Tuesday = 2,

    [JsonStringEnumMemberName("wednesday")]
    Wednesday = 3,

    [JsonStringEnumMemberName("thursday")]
    Thursday = 4,

    [JsonStringEnumMemberName("friday")]
    Friday = 5,

    [JsonStringEnumMemberName("saturday")]
    Saturday = 6,

    [JsonStringEnumMemberName("sunday")]
    Sunday = 7,
}
