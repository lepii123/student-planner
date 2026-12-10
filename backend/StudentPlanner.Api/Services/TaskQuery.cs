using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Filtri, pretraga i poredak popisa zadataka (GET /tasks) kao EF upit — sve se izvodi u bazi,
/// pa straničenje broji i vraća samo traženu stranicu. Izdvojeno iz TaskService radi preglednosti.
/// </summary>
public static class TaskQuery
{
    public static IQueryable<TaskItem> Filter(IQueryable<TaskItem> tasks, TaskFilter filter, DateOnly today)
    {
        if (filter.Status is { Count: > 0 } statuses)
        {
            tasks = tasks.Where(t => statuses.Contains(t.Status));
        }
        if (filter.Priority is { Count: > 0 } priorities)
        {
            tasks = tasks.Where(t => priorities.Contains(t.Priority));
        }
        if (filter.Type is { Count: > 0 } types)
        {
            tasks = tasks.Where(t => types.Contains(t.Type));
        }
        if (filter.CourseId is { } courseId)
        {
            tasks = tasks.Where(t => t.CourseId == courseId);
        }
        if (filter.DueFrom is { } dueFrom)
        {
            tasks = tasks.Where(t => t.DueDate >= dueFrom);
        }
        if (filter.DueTo is { } dueTo)
        {
            tasks = tasks.Where(t => t.DueDate <= dueTo);
        }
        if (filter.Urgent == true)
        {
            // 7.2 u SQL-u: "kasni" je uvijek rok danas ili ranije, pa je već sadržan u "rok ≤ sutra".
            // Isto pravilo kao TaskRules.IsUrgent (unit testovi), ovdje kao upit za bazu.
            var tomorrow = today.AddDays(1);
            tasks = tasks.Where(t =>
                (t.Status == TaskItemStatus.Todo || t.Status == TaskItemStatus.InProgress)
                && (t.DueDate <= tomorrow || t.Priority == TaskPriority.Urgent));
        }
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            // MySQL uspoređuje tekst bez razlike velikih i malih slova (zadana kolacija).
            var search = filter.Search.Trim();
            tasks = tasks.Where(t =>
                t.Title.Contains(search) || (t.Description != null && t.Description.Contains(search)));
        }
        return tasks;
    }

    /// <summary>
    /// Po roku (raniji prvi; bez roka na kraju; unutar dana bez vremena = kraj dana, 7.1), zatim
    /// po prioritetu (Urgent prvi), pa po vremenu stvaranja (D37). Zadaci koji kasne imaju najraniji
    /// rok, pa su automatski na vrhu, kako 7.2 traži za hitne.
    /// </summary>
    public static IQueryable<TaskItem> Order(IQueryable<TaskItem> tasks) =>
        tasks
            .OrderBy(t => t.DueDate == null)
            .ThenBy(t => t.DueDate)
            .ThenBy(t => t.DueTime == null)
            .ThenBy(t => t.DueTime)
            // Prioritet je u bazi tekst, pa bi ga SQL poredao abecedno; CASE daje pravi redoslijed.
            .ThenBy(t => t.Priority == TaskPriority.Urgent ? 0
                : t.Priority == TaskPriority.High ? 1
                : t.Priority == TaskPriority.Medium ? 2
                : 3)
            .ThenBy(t => t.CreatedAtUtc)
            .ThenBy(t => t.Id);

    /// <summary>Redak popisa (zadatak, kolegij, broj podzadataka) u jednom SQL upitu; popis i dashboard.</summary>
    public static IQueryable<TaskMapping.ListRow> ToListRows(this IQueryable<TaskItem> tasks) =>
        tasks.Select(t => new TaskMapping.ListRow(
            t,
            t.Course == null ? null : t.Course.Name,
            t.Course == null ? null : t.Course.Color,
            t.Subtasks.Count,
            t.Subtasks.Count(s => s.IsDone)));
}
