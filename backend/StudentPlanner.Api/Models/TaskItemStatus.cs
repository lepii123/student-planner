using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Models;

/// <summary>
/// Status zadatka (PLAN 8.2; "TaskStatus" u planu). Ime nije TaskStatus jer bi se sudaralo sa
/// System.Threading.Tasks.TaskStatus, koji je uključen u svaku datoteku (D37). "Kasni" nije
/// status nego izračun (7.2).
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<TaskItemStatus>))]
public enum TaskItemStatus
{
    [JsonStringEnumMemberName("todo")]
    Todo,

    [JsonStringEnumMemberName("inProgress")]
    InProgress,

    [JsonStringEnumMemberName("completed")]
    Completed,

    /// <summary>Odustao; ne broji se u produktivnost (7.3).</summary>
    [JsonStringEnumMemberName("cancelled")]
    Cancelled,
}
