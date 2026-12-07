using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Tasks;

/// <summary>
/// Tijelo POST /tasks: polja zadatka i, neobavezno, podzadaci (najviše 50, PLAN 9.3). Novi zadatak
/// je uvijek "todo". Prije ovoga tijelo provjerava JSON Schema (Schemas/create-task.schema.json);
/// ova pravila moraju ostati usklađena s njom.
/// </summary>
public sealed class CreateTaskRequest : SaveTaskRequest
{
    [MaxLength(50)]
    public List<SaveSubtaskRequest>? Subtasks { get; init; }
}
