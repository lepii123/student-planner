using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Extensions;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Zadaci prijavljenog korisnika (PLAN 7.1, 7.2, 8.1, 9.2). Svaki upit filtrira po UserId, pa je
/// tuđi zadatak "nepostojeći" (404). Kolegij iz zahtjeva mora biti korisnikov (400 uz CourseId, 8.4).
/// Status se mijenja samo kroz ChangeStatusAsync, koji vodi CompletedAtUtc (D14, D15).
/// </summary>
public sealed class TaskService(AppDbContext db, UserClock clock, TimeProvider timeProvider)
{
    public async Task<PagedResponse<TaskListItemResponse>> GetPageAsync(string userId, TaskFilter filter)
    {
        var now = await clock.NowAsync(userId);
        var query = TaskQuery.Filter(UserTasks(userId), filter, DateOnly.FromDateTime(now));

        var totalCount = await query.CountAsync();
        // AsNoTracking: popis se samo čita, pa EF ne treba pratiti promjene tih zadataka.
        var rows = await TaskQuery.Order(query.AsNoTracking())
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(t => new TaskMapping.ListRow(
                t,
                t.Course == null ? null : t.Course.Name,
                t.Course == null ? null : t.Course.Color,
                t.Subtasks.Count,
                t.Subtasks.Count(s => s.IsDone)))
            .ToListAsync();

        var items = rows.Select(row => TaskMapping.ToListItem(row, now)).ToList();
        return new PagedResponse<TaskListItemResponse>(items, filter.Page, filter.PageSize, totalCount);
    }

    public async Task<ServiceResult<TaskResponse>> GetAsync(string userId, int id)
    {
        var task = await LoadAsync(userId, id);
        return task is null
            ? ServiceResult<TaskResponse>.NotFound()
            : ServiceResult<TaskResponse>.Ok(TaskMapping.ToResponse(task, await clock.NowAsync(userId)));
    }

    /// <summary>Novi zadatak je uvijek Todo; podzadaci (ako ih ima) dobivaju redoslijed kojim su poslani.</summary>
    public async Task<ServiceResult<TaskResponse>> CreateAsync(string userId, CreateTaskRequest request)
    {
        var (course, invalid) = await ValidateAsync(userId, request);
        if (invalid is not null)
        {
            return invalid;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var task = new TaskItem { UserId = userId, Status = TaskItemStatus.Todo, CreatedAtUtc = now };
        Apply(task, request, course, now);
        task.Subtasks = (request.Subtasks ?? [])
            .Select((subtask, index) => new Subtask
            {
                Title = subtask.Title.Trim(),
                IsDone = subtask.IsDone,
                Order = index + 1,
            })
            .ToList();

        db.TaskItems.Add(task);
        await db.SaveChangesAsync();
        return ServiceResult<TaskResponse>.Ok(TaskMapping.ToResponse(task, await clock.NowAsync(userId)));
    }

    /// <summary>Puna izmjena polja zadatka (PUT); status i podzadaci se ovdje ne mijenjaju.</summary>
    public async Task<ServiceResult<TaskResponse>> UpdateAsync(string userId, int id, SaveTaskRequest request)
    {
        var task = await LoadAsync(userId, id);
        if (task is null)
        {
            return ServiceResult<TaskResponse>.NotFound();
        }
        var (course, invalid) = await ValidateAsync(userId, request);
        if (invalid is not null)
        {
            return invalid;
        }

        Apply(task, request, course, timeProvider.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync();
        return ServiceResult<TaskResponse>.Ok(TaskMapping.ToResponse(task, await clock.NowAsync(userId)));
    }

    /// <summary>PATCH statusa: CompletedAtUtc se upisuje pri završetku i briše pri povratku (TaskRules).</summary>
    public async Task<ServiceResult<TaskResponse>> ChangeStatusAsync(
        string userId, int id, ChangeTaskStatusRequest request)
    {
        var task = await LoadAsync(userId, id);
        if (task is null)
        {
            return ServiceResult<TaskResponse>.NotFound();
        }

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
        var newStatus = request.Status!.Value;
        task.CompletedAtUtc = TaskRules.CompletedAtAfter(task.Status, newStatus, task.CompletedAtUtc, nowUtc);
        task.Status = newStatus;
        task.UpdatedAtUtc = nowUtc;

        await db.SaveChangesAsync();
        return ServiceResult<TaskResponse>.Ok(TaskMapping.ToResponse(task, await clock.NowAsync(userId)));
    }

    /// <summary>Briše zadatak; podzadaci se brišu kaskadno u bazi (8.3).</summary>
    public async Task<ServiceResult> DeleteAsync(string userId, int id)
    {
        var task = await UserTasks(userId).SingleOrDefaultAsync(t => t.Id == id);
        if (task is null)
        {
            return ServiceResult.NotFound();
        }

        db.TaskItems.Remove(task);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // --- pomoćne metode ---

    /// <summary>Svi upiti počinju odavde: samo zadaci tog korisnika.</summary>
    private IQueryable<TaskItem> UserTasks(string userId) =>
        db.TaskItems.Where(t => t.UserId == userId);

    private Task<TaskItem?> LoadAsync(string userId, int id) =>
        UserTasks(userId)
            .Include(t => t.Course)
            .Include(t => t.Subtasks)
            .SingleOrDefaultAsync(t => t.Id == id);

    /// <summary>
    /// Pravila koja atributi ne mogu provjeriti: vrijeme roka samo uz datum, kolegij mora biti
    /// korisnikov (tuđi i nepostojeći izgledaju isto). Vraća sve greške odjednom.
    /// </summary>
    private async Task<(Course? Course, ServiceResult<TaskResponse>? Invalid)> ValidateAsync(
        string userId, SaveTaskRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (request.DueTime is not null && request.DueDate is null)
        {
            errors[nameof(SaveTaskRequest.DueTime)] = ["Due time requires a due date."];
        }

        Course? course = null;
        if (request.CourseId is { } courseId)
        {
            course = await db.Courses.SingleOrDefaultAsync(c => c.Id == courseId && c.UserId == userId);
            if (course is null)
            {
                errors[nameof(SaveTaskRequest.CourseId)] = ["Course not found."];
            }
        }

        return errors.Count == 0 ? (course, null) : (null, ServiceResult<TaskResponse>.Invalid(errors));
    }

    private static void Apply(TaskItem task, SaveTaskRequest request, Course? course, DateTime nowUtc)
    {
        // Vrijednosti enuma nisu null: [Required] je već odbio zahtjev bez njih (400 prije servisa).
        task.Title = request.Title.Trim();
        task.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        task.Type = request.Type!.Value;
        task.Priority = request.Priority!.Value;
        task.CourseId = course?.Id;
        task.Course = course;
        task.DueDate = request.DueDate;
        task.DueTime = request.DueTime?.TruncateToMinutes();
        task.EstimatedMinutes = request.EstimatedMinutes;
        task.UpdatedAtUtc = nowUtc;
    }
}
