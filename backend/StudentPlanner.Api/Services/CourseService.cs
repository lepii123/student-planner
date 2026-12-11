using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Courses;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Kolegiji prijavljenog korisnika (PLAN 8.1, 8.4, 9.2). Svaki upit filtrira po UserId, pa je
/// tuđi kolegij "nepostojeći" (404). Semestar iz zahtjeva mora biti korisnikov — inače 400 uz
/// polje SemesterId (8.4: referencirani semestar mora pripadati istom korisniku).
/// </summary>
public sealed class CourseService(AppDbContext db, TimeProvider timeProvider)
{
    /// <summary>Kolegiji korisnika po nazivu; uz semesterId samo kolegiji tog semestra.</summary>
    public async Task<IReadOnlyList<CourseResponse>> GetAllAsync(string userId, int? semesterId)
    {
        var courses = await UserCourses(userId)
            .Where(c => semesterId == null || c.SemesterId == semesterId)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return courses.Select(ToResponse).ToList();
    }

    public async Task<ServiceResult<CourseResponse>> GetAsync(string userId, int id)
    {
        var course = await FindAsync(userId, id);
        return course is null
            ? ServiceResult<CourseResponse>.NotFound()
            : ServiceResult<CourseResponse>.Ok(ToResponse(course));
    }

    public async Task<ServiceResult<CourseResponse>> CreateAsync(string userId, SaveCourseRequest request)
    {
        if (await ValidateSemesterAsync(userId, request) is { } invalid)
        {
            return invalid;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var course = new Course { UserId = userId, CreatedAtUtc = now };
        Apply(course, request, now);

        db.Courses.Add(course);
        await db.SaveChangesAsync();
        return ServiceResult<CourseResponse>.Ok(ToResponse(course));
    }

    /// <summary>Izmjena; može i premjestiti kolegij u drugi semestar istog korisnika.</summary>
    public async Task<ServiceResult<CourseResponse>> UpdateAsync(string userId, int id, SaveCourseRequest request)
    {
        var course = await FindAsync(userId, id);
        if (course is null)
        {
            return ServiceResult<CourseResponse>.NotFound();
        }
        if (await ValidateSemesterAsync(userId, request) is { } invalid)
        {
            return invalid;
        }

        Apply(course, request, timeProvider.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync();
        return ServiceResult<CourseResponse>.Ok(ToResponse(course));
    }

    /// <summary>
    /// Konačna ocjena (7.7, D47): 1–5 ili null (briše ocjenu). Dopuštena za kolegij bilo kojeg
    /// semestra; ostala polja kolegija se ne mijenjaju.
    /// </summary>
    public async Task<ServiceResult<CourseResponse>> SetGradeAsync(string userId, int id, SaveGradeRequest request)
    {
        var course = await FindAsync(userId, id);
        if (course is null)
        {
            return ServiceResult<CourseResponse>.NotFound();
        }

        course.FinalGrade = request.FinalGrade;
        course.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync();
        return ServiceResult<CourseResponse>.Ok(ToResponse(course));
    }

    /// <summary>Briše kolegij i njegov raspored (kaskada u bazi). Od 3.4 zadacima postavlja CourseId = null (8.3).</summary>
    public async Task<ServiceResult> DeleteAsync(string userId, int id)
    {
        var course = await FindAsync(userId, id);
        if (course is null)
        {
            return ServiceResult.NotFound();
        }

        db.Courses.Remove(course);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // --- pomoćne metode ---

    /// <summary>Svi upiti počinju odavde: samo kolegiji tog korisnika.</summary>
    private IQueryable<Course> UserCourses(string userId) =>
        db.Courses.Where(c => c.UserId == userId);

    private Task<Course?> FindAsync(string userId, int id) =>
        UserCourses(userId).SingleOrDefaultAsync(c => c.Id == id);

    /// <summary>Tuđi i nepostojeći semestar izgledaju isto ("not found"), da se ne otkriva što postoji.</summary>
    private async Task<ServiceResult<CourseResponse>?> ValidateSemesterAsync(string userId, SaveCourseRequest request)
    {
        var semesterExists = await db.Semesters
            .AnyAsync(s => s.Id == request.SemesterId && s.UserId == userId);
        return semesterExists
            ? null
            : ServiceResult<CourseResponse>.Invalid(nameof(SaveCourseRequest.SemesterId), "Semester not found.");
    }

    private static void Apply(Course course, SaveCourseRequest request, DateTime now)
    {
        course.SemesterId = request.SemesterId!.Value;
        course.Name = request.Name.Trim();
        course.Abbreviation = string.IsNullOrWhiteSpace(request.Abbreviation) ? null : request.Abbreviation.Trim();
        course.Color = request.Color.ToUpperInvariant();
        course.Ects = request.Ects!.Value;
        course.UpdatedAtUtc = now;
    }

    private static CourseResponse ToResponse(Course course) => new(
        course.Id,
        course.SemesterId,
        course.Name,
        course.Abbreviation,
        course.Color,
        course.Ects,
        course.FinalGrade,
        course.CreatedAtUtc,
        course.UpdatedAtUtc);
}
