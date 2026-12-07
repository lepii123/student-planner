using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Models;

/// <summary>Vrsta zadatka (PLAN 8.2). Ispit, kolokvij i seminar su zadaci s rokom (D6).</summary>
[JsonConverter(typeof(JsonStringEnumConverter<TaskType>))]
public enum TaskType
{
    /// <summary>Zadaća.</summary>
    [JsonStringEnumMemberName("assignment")]
    Assignment,

    [JsonStringEnumMemberName("exam")]
    Exam,

    /// <summary>Kolokvij.</summary>
    [JsonStringEnumMemberName("colloquium")]
    Colloquium,

    [JsonStringEnumMemberName("seminar")]
    Seminar,

    [JsonStringEnumMemberName("project")]
    Project,

    [JsonStringEnumMemberName("other")]
    Other,
}
