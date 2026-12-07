using System.ComponentModel.DataAnnotations;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Tasks;

/// <summary>
/// Upit GET /tasks (PLAN 9.2). Status, prioritet i vrsta primaju više vrijednosti
/// (?status=todo&amp;status=inProgress = otvoreni zadaci, D37). Prazan filtar = bez ograničenja.
/// </summary>
public sealed class TaskFilter : IValidatableObject
{
    public List<TaskItemStatus>? Status { get; init; }

    public List<TaskPriority>? Priority { get; init; }

    public List<TaskType>? Type { get; init; }

    public int? CourseId { get; init; }

    /// <summary>Rok od (uključivo); zadaci bez roka tada ispadaju.</summary>
    public DateOnly? DueFrom { get; init; }

    /// <summary>Rok do (uključivo).</summary>
    public DateOnly? DueTo { get; init; }

    /// <summary>true = samo hitni zadaci (7.2).</summary>
    public bool? Urgent { get; init; }

    /// <summary>Traži u naslovu i opisu, bez razlike velikih i malih slova.</summary>
    [StringLength(200)]
    public string? Search { get; init; }

    /// <summary>
    /// Najviše 1000 (D37): i uz 20 po stranici to je 20 000 zadataka. Granica čuva izračun pomaka
    /// (page − 1) · pageSize od prekoračenja raspona int-a (bez nje → negativan pomak i 500).
    /// </summary>
    [Range(1, 1000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;

    /// <summary>Raspon rokova mora imati smisla (kao kraj semestra nakon početka).</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DueFrom > DueTo)
        {
            yield return new ValidationResult("DueTo must not be before DueFrom.", [nameof(DueTo)]);
        }
    }
}
