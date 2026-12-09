using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Events;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Vlastiti događaji prijavljenog korisnika (PLAN 8.1, 9.2). Svaki upit filtrira po UserId, pa je
/// tuđi događaj "nepostojeći" (404). Kolegij iz zahtjeva mora biti korisnikov (400 uz CourseId, 8.4).
/// Popisa nema: događaji se čitaju kroz kalendar (GET /calendar, korak 4.2).
/// </summary>
public sealed class EventService(AppDbContext db, TimeProvider timeProvider)
{
    public async Task<ServiceResult<EventResponse>> GetAsync(string userId, int id)
    {
        var calendarEvent = await LoadAsync(userId, id);
        return calendarEvent is null
            ? ServiceResult<EventResponse>.NotFound()
            : ServiceResult<EventResponse>.Ok(ToResponse(calendarEvent));
    }

    public async Task<ServiceResult<EventResponse>> CreateAsync(string userId, SaveEventRequest request)
    {
        var (course, invalid) = await ValidateAsync(userId, request);
        if (invalid is not null)
        {
            return invalid;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var calendarEvent = new CalendarEvent { UserId = userId, CreatedAtUtc = now };
        Apply(calendarEvent, request, course, now);

        db.CalendarEvents.Add(calendarEvent);
        await db.SaveChangesAsync();
        return ServiceResult<EventResponse>.Ok(ToResponse(calendarEvent));
    }

    /// <summary>Puna izmjena (PUT, D14).</summary>
    public async Task<ServiceResult<EventResponse>> UpdateAsync(string userId, int id, SaveEventRequest request)
    {
        var calendarEvent = await LoadAsync(userId, id);
        if (calendarEvent is null)
        {
            return ServiceResult<EventResponse>.NotFound();
        }
        var (course, invalid) = await ValidateAsync(userId, request);
        if (invalid is not null)
        {
            return invalid;
        }

        Apply(calendarEvent, request, course, timeProvider.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync();
        return ServiceResult<EventResponse>.Ok(ToResponse(calendarEvent));
    }

    public async Task<ServiceResult> DeleteAsync(string userId, int id)
    {
        var calendarEvent = await UserEvents(userId).SingleOrDefaultAsync(e => e.Id == id);
        if (calendarEvent is null)
        {
            return ServiceResult.NotFound();
        }

        db.CalendarEvents.Remove(calendarEvent);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // --- pomoćne metode ---

    /// <summary>Svi upiti počinju odavde: samo događaji tog korisnika.</summary>
    private IQueryable<CalendarEvent> UserEvents(string userId) =>
        db.CalendarEvents.Where(e => e.UserId == userId);

    private Task<CalendarEvent?> LoadAsync(string userId, int id) =>
        UserEvents(userId).Include(e => e.Course).SingleOrDefaultAsync(e => e.Id == id);

    /// <summary>
    /// Pravila koja atributi ne mogu provjeriti: vrijeme (EventRules) i kolegij korisnika (tuđi i
    /// nepostojeći izgledaju isto). Vraća sve greške odjednom.
    /// </summary>
    private async Task<(Course? Course, ServiceResult<EventResponse>? Invalid)> ValidateAsync(
        string userId, SaveEventRequest request)
    {
        // Nisu null: [Required] je već odbio zahtjev bez njih (400 prije servisa).
        var errors = EventRules.Validate(request.StartAtUtc!.Value, request.EndAtUtc!.Value);

        Course? course = null;
        if (request.CourseId is { } courseId)
        {
            course = await db.Courses.SingleOrDefaultAsync(c => c.Id == courseId && c.UserId == userId);
            if (course is null)
            {
                errors[nameof(SaveEventRequest.CourseId)] = ["Course not found."];
            }
        }

        return errors.Count == 0 ? (course, null) : (null, ServiceResult<EventResponse>.Invalid(errors));
    }

    private static void Apply(CalendarEvent calendarEvent, SaveEventRequest request, Course? course, DateTime nowUtc)
    {
        calendarEvent.Title = request.Title.Trim();
        calendarEvent.Description = Clean(request.Description);
        calendarEvent.Category = request.Category!.Value;
        // Validate je potvrdio da oba vremena imaju oznaku zone, pa ToUtcMinute ne vraća null.
        calendarEvent.StartAtUtc = EventRules.ToUtcMinute(request.StartAtUtc!.Value)!.Value;
        calendarEvent.EndAtUtc = EventRules.ToUtcMinute(request.EndAtUtc!.Value)!.Value;
        calendarEvent.CourseId = course?.Id;
        calendarEvent.Course = course;
        calendarEvent.Location = Clean(request.Location);
        calendarEvent.UpdatedAtUtc = nowUtc;
    }

    /// <summary>Prazan ili samo razmaci → null (polje nije zadano).</summary>
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static EventResponse ToResponse(CalendarEvent e) => new(
        e.Id, e.CourseId, e.Course?.Name, e.Course?.Color, e.Title, e.Description, e.Category,
        e.StartAtUtc, e.EndAtUtc, e.Location, e.CreatedAtUtc, e.UpdatedAtUtc);
}
