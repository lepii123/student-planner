using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Dtos.Calendar;

/// <summary>Odakle je stavka kalendara (PLAN 9.2, 6.1 — svaki izvor ima svoj stil).</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CalendarSource>))]
public enum CalendarSource
{
    /// <summary>Vlastiti događaj (CalendarEvent); jedini koji se uređuje iz kalendara.</summary>
    [JsonStringEnumMemberName("event")]
    Event,

    /// <summary>Rok zadatka (TaskItem s DueDate).</summary>
    [JsonStringEnumMemberName("deadline")]
    Deadline,

    /// <summary>Termin rasporeda, generiran u letu (7.5).</summary>
    [JsonStringEnumMemberName("lecture")]
    Lecture,

    /// <summary>Događaj iz Google Calendara (Faza 6).</summary>
    [JsonStringEnumMemberName("google")]
    Google,
}
