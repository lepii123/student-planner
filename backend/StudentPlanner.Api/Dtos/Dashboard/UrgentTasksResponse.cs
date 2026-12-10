using StudentPlanner.Api.Dtos.Tasks;

namespace StudentPlanner.Api.Dtos.Dashboard;

/// <summary>Hitni zadaci (7.2): prvih nekoliko istim redom kao popis s filtrom „hitno“ i ukupan broj („Prikaži sve (N)“).</summary>
public sealed record UrgentTasksResponse(IReadOnlyList<TaskListItemResponse> Items, int TotalCount);
