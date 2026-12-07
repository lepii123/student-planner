namespace StudentPlanner.Api.Models;

/// <summary>
/// Zadatak: zadaća, ispit, kolokvij, seminar… (PLAN 8.1, D6). Ime nije "Task" zbog sukoba sa
/// System.Threading.Tasks.Task. "Kasni" i "hitno" se računaju, ne spremaju (7.2, TaskRules).
/// </summary>
public sealed class TaskItem
{
    public int Id { get; set; }

    /// <summary>Vlasnik; uvijek iz claimsa, nikad iz zahtjeva (8.4).</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Kolegij istog korisnika ili null. Brisanje kolegija postavlja null (8.3).</summary>
    public int? CourseId { get; set; }

    public Course? Course { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskType Type { get; set; }

    public TaskPriority Priority { get; set; }

    /// <summary>Mijenja se samo kroz PATCH /tasks/{id}/status (D14).</summary>
    public TaskItemStatus Status { get; set; }

    /// <summary>Lokalni datum roka (7.1, D12).</summary>
    public DateOnly? DueDate { get; set; }

    /// <summary>Lokalno vrijeme roka; bez njega rok vrijedi do kraja dana. Samo uz DueDate.</summary>
    public TimeOnly? DueTime { get; set; }

    /// <summary>Procjena trajanja u minutama (1–10000), npr. za "~8 h učenja" (7.4).</summary>
    public int? EstimatedMinutes { get; set; }

    /// <summary>Kad je zadatak završen; postavlja ga samo server pri promjeni statusa (D15).</summary>
    public DateTime? CompletedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public List<Subtask> Subtasks { get; set; } = [];
}
