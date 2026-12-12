using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Dashboard;
using StudentPlanner.Api.Dtos.Tasks;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Dashboard prijavljenog korisnika (PLAN 6.2, 7.2–7.4, 9.2, D45). Svaki upit kreće od korisnikovih
/// zadataka (UserId), pa tuđi podaci nikad ne ulaze u brojke (obavijest je zajednička svima).
/// Sve „danas“ je u zoni korisnika.
/// </summary>
public sealed class DashboardService(
    AppDbContext db, UserClock clock, CalendarService calendar, AnnouncementService announcements,
    TimeProvider timeProvider)
{
    public async Task<DashboardResponse> GetAsync(string userId)
    {
        var zone = await clock.ZoneAsync(userId);
        var nowLocal = clock.NowIn(zone);
        var today = DateOnly.FromDateTime(nowLocal);
        var tasks = db.TaskItems.AsNoTracking().Where(t => t.UserId == userId);

        // Upiti idu jedan za drugim: isti DbContext ne smije raditi dva upita istodobno.
        return new DashboardResponse(
            await db.Semesters.AnyAsync(s => s.UserId == userId),
            await UrgentAsync(tasks, nowLocal),
            await ExamsAsync(tasks, today),
            await TodayAsync(tasks, today),
            await WeekAsync(tasks, today, zone),
            await OnTimeAsync(tasks, zone),
            await calendar.ItemsAsync(userId, today, today.AddDays(1), zone),
            await announcements.GetLatestAsync());
    }

    /// <summary>Isti filtar i poredak kao GET /tasks?urgent=true, pa „Prikaži sve (N)“ nastavlja isti popis.</summary>
    private static async Task<UrgentTasksResponse> UrgentAsync(IQueryable<TaskItem> tasks, DateTime nowLocal)
    {
        var urgent = TaskQuery.Filter(tasks, new TaskFilter { Urgent = true }, DateOnly.FromDateTime(nowLocal));
        var rows = await TaskQuery.Order(urgent).Take(DashboardRules.UrgentShown).ToListRows().ToListAsync();
        return new UrgentTasksResponse(
            rows.Select(row => TaskMapping.ToListItem(row, nowLocal)).ToList(), await urgent.CountAsync());
    }

    private static Task<List<ExamCountdownResponse>> ExamsAsync(IQueryable<TaskItem> tasks, DateOnly today) =>
        DashboardRules.Exams(tasks, today)
            .Select(t => new ExamCountdownResponse(
                t.Id,
                t.Title,
                t.Type,
                t.Course == null ? null : t.Course.Name,
                t.Course == null ? null : t.Course.Color,
                t.DueDate!.Value,
                t.DueTime,
                t.EstimatedMinutes))
            .ToListAsync();

    /// <summary>Napredak danas (7.3): zadaci s rokom danas bez otkazanih; završeni prema statusu.</summary>
    private static async Task<TodayProgressResponse> TodayAsync(IQueryable<TaskItem> tasks, DateOnly today)
    {
        var dueToday = tasks.Where(t => t.DueDate == today && t.Status != TaskItemStatus.Cancelled);
        return new TodayProgressResponse(
            await dueToday.CountAsync(t => t.Status == TaskItemStatus.Completed), await dueToday.CountAsync());
    }

    /// <summary>Završeni u tekućem tjednu (pon–ned, lokalno); granice tjedna se za upit pretvore u UTC.</summary>
    private static async Task<List<WeekDayResponse>> WeekAsync(IQueryable<TaskItem> tasks, DateOnly today, TimeZoneInfo zone)
    {
        var monday = LectureOccurrences.MondayOf(today);
        var fromUtc = LocalTimeConverter.ToUtc(monday, TimeOnly.MinValue, zone);
        var toUtc = LocalTimeConverter.ToUtc(monday.AddDays(7), TimeOnly.MinValue, zone);

        var completedAt = await tasks
            .Where(t => t.Status == TaskItemStatus.Completed
                && t.CompletedAtUtc >= fromUtc && t.CompletedAtUtc < toUtc)
            .Select(t => t.CompletedAtUtc!.Value)
            .ToListAsync();
        return DashboardRules.Week(today, completedAt, zone);
    }

    /// <summary>Zadaci s rokom završeni u zadnjih 30 dana (7.3); „na vrijeme“ računa DashboardRules.</summary>
    private async Task<OnTimeResponse> OnTimeAsync(IQueryable<TaskItem> tasks, TimeZoneInfo zone)
    {
        var sinceUtc = timeProvider.GetUtcNow().UtcDateTime.AddDays(-DashboardRules.OnTimeWindowDays);
        var completed = await tasks
            .Where(t => t.Status == TaskItemStatus.Completed && t.DueDate != null && t.CompletedAtUtc >= sinceUtc)
            .Select(t => new DashboardRules.CompletedDeadline(t.DueDate!.Value, t.DueTime, t.CompletedAtUtc!.Value))
            .ToListAsync();
        return DashboardRules.OnTime(completed, zone);
    }
}
