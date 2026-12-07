using System.ComponentModel.DataAnnotations;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Tasks;

/// <summary>
/// Tijelo PUT /tasks/{id} (i osnova za POST, CreateTaskRequest). Status se ovdje ne mijenja — za
/// to je PATCH /tasks/{id}/status (D14). Servis provjerava kolegij (400 uz CourseId) i da
/// vrijeme roka ide samo uz datum (400 uz DueTime).
/// </summary>
/// <remarks>
/// Klasa (a ne record) da je CreateTaskRequest može naslijediti i samo dodati podzadatke.
/// Enumi su nullable uz [Required]: izostavljena vrsta ne smije tiho postati "assignment".
/// </remarks>
public class SaveTaskRequest
{
    [Required, StringLength(200)]
    public string Title { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }

    [Required, EnumDataType(typeof(TaskType))]
    public TaskType? Type { get; init; }

    [Required, EnumDataType(typeof(TaskPriority))]
    public TaskPriority? Priority { get; init; }

    public int? CourseId { get; init; }

    public DateOnly? DueDate { get; init; }

    public TimeOnly? DueTime { get; init; }

    [Range(1, 10000)]
    public int? EstimatedMinutes { get; init; }
}
