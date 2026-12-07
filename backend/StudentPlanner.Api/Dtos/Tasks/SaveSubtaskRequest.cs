using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Tasks;

/// <summary>Podzadatak u POST /tasks, POST /tasks/{id}/subtasks i PUT …/subtasks/{subtaskId}.</summary>
/// <param name="IsDone">Izostavljeno = false (nov podzadatak nije gotov).</param>
public sealed record SaveSubtaskRequest(
    [Required, StringLength(200)] string Title,
    bool IsDone = false);
