namespace StudentPlanner.Api.Models;

/// <summary>Podzadatak (stavka popisa) unutar zadatka (PLAN 8.1). Briše se sa zadatkom (8.3).</summary>
public sealed class Subtask
{
    public int Id { get; set; }

    public int TaskItemId { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool IsDone { get; set; }

    /// <summary>Redoslijed prikaza = redoslijed dodavanja (D37).</summary>
    public int Order { get; set; }
}
