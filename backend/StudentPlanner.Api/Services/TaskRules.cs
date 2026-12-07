using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Pravila zadataka kao čiste funkcije (bez baze), da se mogu unit testirati (PLAN 7.1, 7.2).
/// "Sada" je LOKALNO vrijeme korisnika (UserClock.NowAsync), jer je i rok lokalni (D12).
/// </summary>
public static class TaskRules
{
    /// <summary>Otvoren = Todo ili InProgress (7.2).</summary>
    public static bool IsOpen(TaskItemStatus status) =>
        status is TaskItemStatus.Todo or TaskItemStatus.InProgress;

    /// <summary>
    /// Je li rok prošao (7.1): rok bez vremena vrijedi cijeli taj dan, pa prolazi tek u ponoć
    /// (od idućeg dana); rok s vremenom prolazi čim to vrijeme prođe. Bez roka nikad.
    /// </summary>
    public static bool IsDuePassed(DateOnly? dueDate, TimeOnly? dueTime, DateTime nowLocal)
    {
        if (dueDate is not { } date)
        {
            return false;
        }
        return dueTime is { } time
            ? date.ToDateTime(time) < nowLocal
            : date < DateOnly.FromDateTime(nowLocal);
    }

    /// <summary>Kasni = otvoren i rok je prošao (izračun, ne status; 7.2).</summary>
    public static bool IsOverdue(TaskItem task, DateTime nowLocal) =>
        IsOpen(task.Status) && IsDuePassed(task.DueDate, task.DueTime, nowLocal);

    /// <summary>Hitan = otvoren i (kasni ILI rok je danas ili sutra ILI prioritet je Urgent) (7.2).</summary>
    public static bool IsUrgent(TaskItem task, DateTime nowLocal)
    {
        if (!IsOpen(task.Status))
        {
            return false;
        }

        var tomorrow = DateOnly.FromDateTime(nowLocal).AddDays(1);
        return IsOverdue(task, nowLocal)
            || task.DueDate <= tomorrow
            || task.Priority == TaskPriority.Urgent;
    }

    /// <summary>
    /// CompletedAtUtc nakon promjene statusa (D15): ulazak u Completed upisuje trenutak, ostanak u
    /// Completed ga ne mijenja (ponovljeni PATCH ne pomiče "završeno"), a izlazak iz Completed ga briše.
    /// </summary>
    public static DateTime? CompletedAtAfter(
        TaskItemStatus oldStatus, TaskItemStatus newStatus, DateTime? completedAtUtc, DateTime nowUtc) =>
        newStatus != TaskItemStatus.Completed ? null
        : oldStatus == TaskItemStatus.Completed ? completedAtUtc
        : nowUtc;
}
