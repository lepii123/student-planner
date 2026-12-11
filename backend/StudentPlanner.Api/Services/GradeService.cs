using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Grades;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Pregled ocjena prijavljenog korisnika (PLAN 7.7, 9.2, D47): prosjek, ECTS ostvaren / upisan i
/// kolegiji, za jedan semestar ili ukupno. Tuđi ili nepostojeći semestar → 404.
/// </summary>
public sealed class GradeService(AppDbContext db)
{
    public async Task<ServiceResult<GradeSummaryResponse>> GetSummaryAsync(string userId, int? semesterId)
    {
        if (semesterId is { } id && !await db.Semesters.AnyAsync(s => s.Id == id && s.UserId == userId))
        {
            return ServiceResult<GradeSummaryResponse>.NotFound();
        }

        // Ukupno: najnoviji semestar prvi; unutar semestra po nazivu kolegija.
        var rows = await (
                from course in db.Courses
                join semester in db.Semesters on course.SemesterId equals semester.Id
                where course.UserId == userId && (semesterId == null || course.SemesterId == semesterId)
                orderby semester.StartDate descending, course.Name
                select new { Course = course, SemesterName = semester.Name })
            .AsNoTracking()
            .ToListAsync();

        var courses = rows
            .Select(row => new GradeCourseResponse(
                row.Course.Id,
                row.Course.Name,
                row.Course.Abbreviation,
                row.Course.Color,
                row.Course.Ects,
                row.Course.FinalGrade,
                GradeRules.IsPassed(row.Course.FinalGrade),
                row.Course.SemesterId,
                row.SemesterName))
            .ToList();

        var grades = courses.Select(c => (c.FinalGrade, c.Ects)).ToList();
        return ServiceResult<GradeSummaryResponse>.Ok(new GradeSummaryResponse(
            semesterId,
            GradeRules.WeightedAverage(grades),
            GradeRules.EarnedEcts(grades),
            courses.Sum(c => c.Ects),
            courses.Count(c => c.Passed),
            courses));
    }
}
