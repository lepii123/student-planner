using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Semesters;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Semestri prijavljenog korisnika (PLAN 7.6, D29, D31, D32):
/// - status (nadolazeći / tekući / završen) računa se iz datuma, nema ručnog aktiviranja ni arhiviranja;
/// - trajanje 12–18 tjedana i bez preklapanja s drugim semestrima istog korisnika (400 uz polje);
/// - mogu se stvarati i uređivati i prošli semestri (unos ranijih ocjena za prosjek).
/// Svaki upit filtrira po UserId, pa tuđi semestar "ne postoji" (404).
/// </summary>
public sealed class SemesterService(AppDbContext db, UserClock userClock, TimeProvider timeProvider)
{
    public async Task<IReadOnlyList<SemesterResponse>> GetAllAsync(string userId)
    {
        var semesters = await UserSemesters(userId)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync();
        var today = await userClock.TodayAsync(userId);
        // Broj kolegija po semestru jednim upitom (za potvrdu brisanja, D34).
        var courseCounts = await db.Courses
            .Where(c => c.UserId == userId)
            .GroupBy(c => c.SemesterId)
            .Select(group => new { SemesterId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(x => x.SemesterId, x => x.Count);

        return semesters.Select(s => ToResponse(s, today, courseCounts.GetValueOrDefault(s.Id))).ToList();
    }

    public async Task<ServiceResult<SemesterResponse>> GetAsync(string userId, int id)
    {
        var semester = await FindAsync(userId, id);
        return semester is null
            ? ServiceResult<SemesterResponse>.NotFound()
            : ServiceResult<SemesterResponse>.Ok(await ResponseAsync(semester, await userClock.TodayAsync(userId)));
    }

    /// <summary>Trenutni semestar (tekući, inače najbliži nadolazeći, inače zadnji završeni) ili 404.</summary>
    public async Task<ServiceResult<SemesterResponse>> GetCurrentAsync(string userId)
    {
        var semesters = await UserSemesters(userId).ToListAsync();
        var today = await userClock.TodayAsync(userId);
        var current = SemesterRules.PickCurrent(semesters, today);

        return current is null
            ? ServiceResult<SemesterResponse>.NotFound()
            : ServiceResult<SemesterResponse>.Ok(await ResponseAsync(current, today));
    }

    public async Task<ServiceResult<SemesterResponse>> CreateAsync(string userId, SaveSemesterRequest request)
    {
        if (await ValidateAsync(userId, request, exceptId: null) is { } invalid)
        {
            return invalid;
        }

        var now = UtcNow();
        var semester = new Semester
        {
            UserId = userId,
            Name = request.Name.Trim(),
            StartDate = request.StartDate!.Value,
            EndDate = request.EndDate!.Value,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
        };

        db.Semesters.Add(semester);
        await db.SaveChangesAsync();
        return ServiceResult<SemesterResponse>.Ok(ToResponse(semester, await userClock.TodayAsync(userId), courseCount: 0));
    }

    public async Task<ServiceResult<SemesterResponse>> UpdateAsync(
        string userId, int id, SaveSemesterRequest request)
    {
        var semester = await FindAsync(userId, id);
        if (semester is null)
        {
            return ServiceResult<SemesterResponse>.NotFound();
        }
        if (await ValidateAsync(userId, request, exceptId: id) is { } invalid)
        {
            return invalid;
        }

        semester.Name = request.Name.Trim();
        semester.StartDate = request.StartDate!.Value;
        semester.EndDate = request.EndDate!.Value;
        semester.UpdatedAtUtc = UtcNow();

        await db.SaveChangesAsync();
        return ServiceResult<SemesterResponse>.Ok(await ResponseAsync(semester, await userClock.TodayAsync(userId)));
    }

    /// <summary>Briše semestar i njegove kolegije (D34; kaskadno brisanje u bazi, CourseConfiguration).</summary>
    public async Task<ServiceResult> DeleteAsync(string userId, int id)
    {
        var semester = await FindAsync(userId, id);
        if (semester is null)
        {
            return ServiceResult.NotFound();
        }

        db.Semesters.Remove(semester);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // --- pomoćne metode ---

    /// <summary>Svi upiti počinju odavde: samo semestri tog korisnika.</summary>
    private IQueryable<Semester> UserSemesters(string userId) =>
        db.Semesters.Where(s => s.UserId == userId);

    private Task<Semester?> FindAsync(string userId, int id) =>
        UserSemesters(userId).SingleOrDefaultAsync(s => s.Id == id);

    /// <summary>
    /// Kraj nakon početka i trajanje 12–18 tjedana (greška uz EndDate, D29); bez preklapanja s
    /// drugim semestrima korisnika (greška uz StartDate, D32). exceptId = semestar koji se uređuje.
    /// </summary>
    private async Task<ServiceResult<SemesterResponse>?> ValidateAsync(
        string userId, SaveSemesterRequest request, int? exceptId)
    {
        var start = request.StartDate!.Value;
        var end = request.EndDate!.Value;

        if (end <= start)
        {
            return ServiceResult<SemesterResponse>.Invalid(
                nameof(SaveSemesterRequest.EndDate), "End date must be after start date.");
        }
        if (!SemesterRules.HasAllowedDuration(start, end))
        {
            return ServiceResult<SemesterResponse>.Invalid(
                nameof(SaveSemesterRequest.EndDate),
                $"Semester must last between {SemesterRules.MinWeeks} and {SemesterRules.MaxWeeks} weeks.");
        }

        // Isti uvjet kao SemesterRules.Overlap, napisan tako da ga EF pretvori u SQL.
        var overlaps = await UserSemesters(userId)
            .AnyAsync(s => s.Id != exceptId && s.StartDate <= end && start <= s.EndDate);
        if (overlaps)
        {
            return ServiceResult<SemesterResponse>.Invalid(
                nameof(SaveSemesterRequest.StartDate), "Semester overlaps with another semester.");
        }
        return null;
    }

    private DateTime UtcNow() => timeProvider.GetUtcNow().UtcDateTime;

    private async Task<SemesterResponse> ResponseAsync(Semester semester, DateOnly today) =>
        ToResponse(semester, today, await db.Courses.CountAsync(c => c.SemesterId == semester.Id));

    private static SemesterResponse ToResponse(Semester semester, DateOnly today, int courseCount) => new(
        semester.Id,
        semester.Name,
        semester.StartDate,
        semester.EndDate,
        SemesterRules.GetStatus(semester.StartDate, semester.EndDate, today),
        courseCount,
        semester.CreatedAtUtc,
        semester.UpdatedAtUtc);
}
