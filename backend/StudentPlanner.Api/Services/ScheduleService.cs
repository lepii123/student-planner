using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Schedule;
using StudentPlanner.Api.Extensions;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Raspored kolegija (PLAN 7.5, 8.1, 9.2). Termin nema UserId, pa svaka operacija prvo provjeri da
/// je kolegij iz URL-a korisnikov: tuđi ili nepostojeći kolegij → 404, a termin drugog kolegija
/// (i kad je korisnikov) → 404, jer ga pod tim URL-om nema.
/// </summary>
public sealed class ScheduleService(AppDbContext db)
{
    /// <summary>Termini kolegija od ponedjeljka do nedjelje, unutar dana po početku.</summary>
    public async Task<ServiceResult<IReadOnlyList<ScheduleSlotResponse>>> GetAllAsync(string userId, int courseId)
    {
        if (!await OwnsCourseAsync(userId, courseId))
        {
            return ServiceResult<IReadOnlyList<ScheduleSlotResponse>>.NotFound();
        }

        var slots = await db.CourseScheduleSlots.Where(s => s.CourseId == courseId).ToListAsync();

        // Poredak u memoriji: dan je u bazi tekst ("Monday"), pa bi ga SQL poredao abecedno.
        // Kolegij ima tek nekoliko termina, pa to ništa ne košta.
        IReadOnlyList<ScheduleSlotResponse> ordered = slots
            .OrderBy(s => s.DayOfWeek)
            .ThenBy(s => s.StartTime)
            .ThenBy(s => s.Id)
            .Select(ToResponse)
            .ToList();
        return ServiceResult<IReadOnlyList<ScheduleSlotResponse>>.Ok(ordered);
    }

    public async Task<ServiceResult<ScheduleSlotResponse>> GetAsync(string userId, int courseId, int slotId)
    {
        var slot = await FindAsync(userId, courseId, slotId);
        return slot is null
            ? ServiceResult<ScheduleSlotResponse>.NotFound()
            : ServiceResult<ScheduleSlotResponse>.Ok(ToResponse(slot));
    }

    public async Task<ServiceResult<ScheduleSlotResponse>> CreateAsync(
        string userId, int courseId, SaveScheduleSlotRequest request)
    {
        if (!await OwnsCourseAsync(userId, courseId))
        {
            return ServiceResult<ScheduleSlotResponse>.NotFound();
        }
        if (Validate(request) is { } invalid)
        {
            return invalid;
        }

        var slot = new CourseScheduleSlot { CourseId = courseId };
        Apply(slot, request);

        db.CourseScheduleSlots.Add(slot);
        await db.SaveChangesAsync();
        return ServiceResult<ScheduleSlotResponse>.Ok(ToResponse(slot));
    }

    public async Task<ServiceResult<ScheduleSlotResponse>> UpdateAsync(
        string userId, int courseId, int slotId, SaveScheduleSlotRequest request)
    {
        var slot = await FindAsync(userId, courseId, slotId);
        if (slot is null)
        {
            return ServiceResult<ScheduleSlotResponse>.NotFound();
        }
        if (Validate(request) is { } invalid)
        {
            return invalid;
        }

        Apply(slot, request);
        await db.SaveChangesAsync();
        return ServiceResult<ScheduleSlotResponse>.Ok(ToResponse(slot));
    }

    public async Task<ServiceResult> DeleteAsync(string userId, int courseId, int slotId)
    {
        var slot = await FindAsync(userId, courseId, slotId);
        if (slot is null)
        {
            return ServiceResult.NotFound();
        }

        db.CourseScheduleSlots.Remove(slot);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // --- pomoćne metode ---

    private Task<bool> OwnsCourseAsync(string userId, int courseId) =>
        db.Courses.AnyAsync(c => c.Id == courseId && c.UserId == userId);

    /// <summary>Termin samo ako pripada tom kolegiju, a kolegij tom korisniku (jedan upit).</summary>
    private Task<CourseScheduleSlot?> FindAsync(string userId, int courseId, int slotId) =>
        db.CourseScheduleSlots.SingleOrDefaultAsync(s =>
            s.Id == slotId
            && s.CourseId == courseId
            && db.Courses.Any(c => c.Id == courseId && c.UserId == userId));

    /// <summary>
    /// Pravilo iz 8.1: kraj nakon početka (termin ne prelazi ponoć). Uspoređuju se vremena kakva će
    /// se spremiti (na minutu), da npr. 10:00:20–10:00:40 ne prođe pa postane 10:00–10:00.
    /// </summary>
    private static ServiceResult<ScheduleSlotResponse>? Validate(SaveScheduleSlotRequest request) =>
        request.EndTime!.Value.TruncateToMinutes() > request.StartTime!.Value.TruncateToMinutes()
            ? null
            : ServiceResult<ScheduleSlotResponse>.Invalid(
                nameof(SaveScheduleSlotRequest.EndTime), "End time must be after start time.");

    private static void Apply(CourseScheduleSlot slot, SaveScheduleSlotRequest request)
    {
        // Vrijednosti nisu null: [Required] je već odbio zahtjev bez njih (400 prije servisa).
        slot.DayOfWeek = request.DayOfWeek!.Value;
        slot.StartTime = request.StartTime!.Value.TruncateToMinutes();
        slot.EndTime = request.EndTime!.Value.TruncateToMinutes();
        slot.Kind = request.Kind!.Value;
        slot.Recurrence = request.Recurrence!.Value;
        slot.Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim();
    }

    private static ScheduleSlotResponse ToResponse(CourseScheduleSlot slot) => new(
        slot.Id,
        slot.CourseId,
        slot.DayOfWeek,
        slot.StartTime,
        slot.EndTime,
        slot.Kind,
        slot.Recurrence,
        slot.Location);
}
