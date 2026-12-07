using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Podzadaci zadatka (PLAN 8.1, 9.2). Podzadatak nema UserId, pa se vlasništvo provjerava preko
/// zadatka: tuđi zadatak i podzadatak drugog zadatka → 404. Svaka promjena osvježi i
/// UpdatedAtUtc zadatka, jer je podzadatak dio zadatka.
/// </summary>
public sealed class SubtaskService(AppDbContext db, TimeProvider timeProvider)
{
    /// <summary>Isto ograničenje kao kod stvaranja zadatka (9.3: do 50 podzadataka).</summary>
    public const int MaxSubtasks = 50;

    public async Task<ServiceResult<SubtaskResponse>> GetAsync(string userId, int taskId, int subtaskId)
    {
        var task = await FindTaskAsync(userId, taskId);
        var subtask = task is null ? null : await FindAsync(taskId, subtaskId);
        return subtask is null
            ? ServiceResult<SubtaskResponse>.NotFound()
            : ServiceResult<SubtaskResponse>.Ok(TaskMapping.ToResponse(subtask));
    }

    /// <summary>Novi podzadatak ide na kraj popisa (redoslijed = redoslijed dodavanja, D37).</summary>
    public async Task<ServiceResult<SubtaskResponse>> CreateAsync(string userId, int taskId, SaveSubtaskRequest request)
    {
        var task = await FindTaskAsync(userId, taskId);
        if (task is null)
        {
            return ServiceResult<SubtaskResponse>.NotFound();
        }

        var existing = await db.Subtasks.Where(s => s.TaskItemId == taskId).Select(s => s.Order).ToListAsync();
        if (existing.Count >= MaxSubtasks)
        {
            return ServiceResult<SubtaskResponse>.Conflict($"A task can have at most {MaxSubtasks} subtasks.");
        }

        var subtask = new Subtask
        {
            TaskItemId = taskId,
            Title = request.Title.Trim(),
            IsDone = request.IsDone,
            Order = existing.Count == 0 ? 1 : existing.Max() + 1,
        };
        db.Subtasks.Add(subtask);
        task.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;

        await db.SaveChangesAsync();
        return ServiceResult<SubtaskResponse>.Ok(TaskMapping.ToResponse(subtask));
    }

    public async Task<ServiceResult<SubtaskResponse>> UpdateAsync(
        string userId, int taskId, int subtaskId, SaveSubtaskRequest request)
    {
        var task = await FindTaskAsync(userId, taskId);
        var subtask = task is null ? null : await FindAsync(taskId, subtaskId);
        if (task is null || subtask is null)
        {
            return ServiceResult<SubtaskResponse>.NotFound();
        }

        subtask.Title = request.Title.Trim();
        subtask.IsDone = request.IsDone;
        task.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;

        await db.SaveChangesAsync();
        return ServiceResult<SubtaskResponse>.Ok(TaskMapping.ToResponse(subtask));
    }

    public async Task<ServiceResult> DeleteAsync(string userId, int taskId, int subtaskId)
    {
        var task = await FindTaskAsync(userId, taskId);
        var subtask = task is null ? null : await FindAsync(taskId, subtaskId);
        if (task is null || subtask is null)
        {
            return ServiceResult.NotFound();
        }

        db.Subtasks.Remove(subtask);
        task.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;

        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // --- pomoćne metode ---

    private Task<TaskItem?> FindTaskAsync(string userId, int taskId) =>
        db.TaskItems.SingleOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

    /// <summary>
    /// Podzadatak samo ako pripada tom zadatku. Poziva se tek nakon FindTaskAsync, koji je već
    /// provjerio da je zadatak korisnikov.
    /// </summary>
    private Task<Subtask?> FindAsync(int taskId, int subtaskId) =>
        db.Subtasks.SingleOrDefaultAsync(s => s.Id == subtaskId && s.TaskItemId == taskId);
}
