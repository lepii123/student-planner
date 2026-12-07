using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Tasks;

/// <summary>
/// Tijelo POST /tasks: polja zadatka i, neobavezno, podzadaci (najviše 50, PLAN 9.3). Novi zadatak
/// je uvijek "todo". U 3.5 se ovo tijelo dodatno provjerava JSON Schemom.
/// </summary>
public sealed class CreateTaskRequest : SaveTaskRequest
{
    [MaxLength(50)]
    public List<SaveSubtaskRequest>? Subtasks { get; init; }
}
