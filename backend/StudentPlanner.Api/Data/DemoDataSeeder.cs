using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Data;

/// <summary>
/// Demo podaci za demo studenta (D40): prošli, tekući i nadolazeći semestar, kolegiji s rasporedom
/// i oko 25 zadataka (DemoData.cs). Samo u razvoju, uz demo korisnike (D23), i samo ako demo
/// student nema ni semestara ni zadataka — postojeći podaci se nikad ne mijenjaju ni ne dupliraju
/// (zadaci ostaju i kad se semestri obrišu, pa uvjet gleda oboje). Za svježe podatke obriše se
/// demo student (README); pri idućem pokretanju backend ga stvori iznova, s podacima.
/// </summary>
public static class DemoDataSeeder
{
    public const string StudentEmail = "student@studentplanner.hr";

    private const string TimeZoneId = "Europe/Zagreb"; // zadana zona korisnika (AppUser)
    private const int SemesterWeeks = 16; // uobičajeno trajanje (D29)
    private static readonly TimeOnly EveningCompletion = new(18, 0); // završetak demo zadatka ranijeg dana

    /// <summary>Poziva se pri pokretanju, nakon demo korisnika; greška se samo zapiše u log (D23).</summary>
    public static async Task TrySeedAsync(IServiceProvider services)
    {
        var options = services.GetRequiredService<IConfiguration>()
            .GetSection(DemoUserOptions.SectionName).Get<DemoUserOptions>() ?? new DemoUserOptions();
        if (!options.Enabled)
        {
            return;
        }

        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DemoDataSeeder));
        try
        {
            if (await SeedAsync(services))
            {
                logger.LogInformation("Demo podaci su stvoreni za {Email}.", StudentEmail);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Demo podaci nisu stvoreni.");
        }
    }

    /// <summary>Stvara podatke ako demo student postoji i nema ništa; vraća je li išta stvoreno.</summary>
    public static async Task<bool> SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();

        var userId = await db.Users.Where(u => u.Email == StudentEmail).Select(u => u.Id).SingleOrDefaultAsync();
        if (userId is null
            || await db.Semesters.AnyAsync(s => s.UserId == userId)
            || await db.TaskItems.AnyAsync(t => t.UserId == userId))
        {
            return false;
        }

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
        var zone = TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), zone).DateTime);
        var monday = LectureOccurrences.MondayOf(today);

        // Sve ili ništa: ako nešto pukne na pola, idući pokušaj kreće od praznog.
        await using var transaction = await db.Database.BeginTransactionAsync();

        // Tekući semestar počinje u ponedjeljak prije 9 tjedana; ostali su 2 tjedna prije/poslije.
        var currentStart = monday.AddDays(-9 * 7);
        var current = NewSemester(userId, currentStart, nowUtc);
        var past = NewSemester(userId, currentStart.AddDays(-(SemesterWeeks + 2) * 7), nowUtc);
        var upcoming = NewSemester(userId, current.EndDate.AddDays(2 * 7 + 1), nowUtc);
        db.Semesters.AddRange(past, current, upcoming);
        await db.SaveChangesAsync(); // treba Id semestara za kolegije

        var currentCourses = AddCourses(db, userId, current.Id, DemoData.CurrentCourses, nowUtc);
        AddCourses(db, userId, past.Id, DemoData.PastCourses, nowUtc);
        AddCourses(db, userId, upcoming.Id, DemoData.UpcomingCourses, nowUtc);
        await db.SaveChangesAsync(); // treba Id kolegija za raspored i zadatke

        foreach (var (seed, course) in currentCourses)
        {
            db.CourseScheduleSlots.AddRange(seed.Slots.Select(slot => new CourseScheduleSlot
            {
                CourseId = course.Id,
                DayOfWeek = slot.Day,
                StartTime = TimeOnly.Parse(slot.Start),
                EndTime = TimeOnly.Parse(slot.End),
                Kind = slot.Kind,
                Recurrence = slot.Recurrence,
                Location = slot.Location,
            }));
        }

        var courseIds = currentCourses.ToDictionary(pair => pair.Seed.Abbreviation, pair => pair.Course.Id);
        db.TaskItems.AddRange(DemoData.Tasks.Select(seed => NewTask(userId, seed, courseIds, today, zone, nowUtc)));
        db.CalendarEvents.AddRange(
            DemoData.Events.Select(seed => NewEvent(userId, seed, courseIds, monday, zone, nowUtc)));
        await db.SaveChangesAsync();

        await transaction.CommitAsync();
        return true;
    }

    private static Semester NewSemester(string userId, DateOnly start, DateTime nowUtc) => new()
    {
        UserId = userId,
        Name = SemesterName(start),
        StartDate = start,
        EndDate = start.AddDays(SemesterWeeks * 7 - 1), // nedjelja 16. tjedna
        CreatedAtUtc = nowUtc,
        UpdatedAtUtc = nowUtc,
    };

    /// <summary>"Zimski semestar 2026./2027." (počinje od kolovoza do siječnja) ili "Ljetni …" (D29).</summary>
    private static string SemesterName(DateOnly start)
    {
        var winter = start.Month >= 8 || start.Month == 1;
        var firstYear = start.Month >= 8 ? start.Year : start.Year - 1;
        return $"{(winter ? "Zimski" : "Ljetni")} semestar {firstYear}./{firstYear + 1}.";
    }

    private static List<(DemoData.CourseSeed Seed, Course Course)> AddCourses(
        AppDbContext db, string userId, int semesterId, DemoData.CourseSeed[] seeds, DateTime nowUtc)
    {
        var pairs = seeds.Select(seed => (seed, new Course
        {
            UserId = userId,
            SemesterId = semesterId,
            Name = seed.Name,
            Abbreviation = seed.Abbreviation,
            Color = seed.Color,
            Ects = seed.Ects,
            FinalGrade = seed.FinalGrade,
            CreatedAtUtc = nowUtc,
            UpdatedAtUtc = nowUtc,
        })).ToList();
        db.Courses.AddRange(pairs.Select(pair => pair.Item2));
        return pairs;
    }

    /// <summary>Lokalni dan i vrijeme iz seeda → UTC u zoni demo studenta (kao i raspored, 7.5).</summary>
    private static CalendarEvent NewEvent(
        string userId, DemoData.EventSeed seed, Dictionary<string, int> courseIds, DateOnly monday,
        TimeZoneInfo zone, DateTime nowUtc)
    {
        var startDate = monday.AddDays(seed.Day);
        var endDate = seed.EndDay < 0 ? startDate : monday.AddDays(seed.EndDay);
        return new CalendarEvent
        {
            UserId = userId,
            CourseId = seed.Course is null ? null : courseIds[seed.Course],
            Title = seed.Title,
            Category = seed.Category,
            StartAtUtc = LocalTimeConverter.ToUtc(startDate, TimeOnly.Parse(seed.Start), zone),
            EndAtUtc = LocalTimeConverter.ToUtc(endDate, TimeOnly.Parse(seed.End), zone),
            Location = seed.Location,
            CreatedAtUtc = nowUtc,
            UpdatedAtUtc = nowUtc,
        };
    }

    private static TaskItem NewTask(
        string userId, DemoData.TaskSeed seed, Dictionary<string, int> courseIds, DateOnly today,
        TimeZoneInfo zone, DateTime nowUtc)
    {
        var dueDate = seed.DueInDays is { } days ? today.AddDays(days) : (DateOnly?)null;
        return new TaskItem
        {
            UserId = userId,
            CourseId = seed.Course is null ? null : courseIds[seed.Course],
            Title = seed.Title,
            Description = seed.Description,
            Type = seed.Type,
            Priority = seed.Priority,
            Status = seed.Status,
            DueDate = dueDate,
            DueTime = seed.DueTime is null ? null : TimeOnly.Parse(seed.DueTime),
            EstimatedMinutes = seed.EstimatedMinutes,
            CompletedAtUtc = CompletedAtUtc(seed, today, zone, nowUtc),
            CreatedAtUtc = nowUtc.AddDays(-30),
            UpdatedAtUtc = nowUtc,
            Subtasks = (seed.Subtasks ?? [])
                .Select((subtask, index) => new Subtask { Title = subtask.Title, IsDone = subtask.Done, Order = index + 1 })
                .ToList(),
        };
    }

    /// <summary>
    /// Trenutak završetka demo zadatka (D40, D15: samo završeni ga imaju). S <c>CompletedDaysAgo</c>: toliko
    /// dana prije danas, ali najranije ponedjeljak ovog tjedna, da se vidi u tjednoj produktivnosti i
    /// kad se seed pokrene u ponedjeljak; danas u trenutku pokretanja (nikad u budućnosti), raniji dan
    /// u 18:00 po lokalnom vremenu. Bez njega: na dan roka (najkasnije jučer; bez roka jučer) u 18:00, a ako
    /// rok tog dana ima ranije vrijeme, sat prije roka — uvijek na vrijeme, u koliko god sati se seed pokrene.
    /// </summary>
    public static DateTime? CompletedAtUtc(DemoData.TaskSeed seed, DateOnly today, TimeZoneInfo zone, DateTime nowUtc)
    {
        if (seed.Status != TaskItemStatus.Completed)
        {
            return null;
        }
        if (seed.CompletedDaysAgo is not { } daysAgo)
        {
            var completedDay = today.AddDays(Math.Min(seed.DueInDays ?? -1, -1));
            var time = EveningCompletion;
            if (seed.DueInDays <= -1 && seed.DueTime is not null)
            {
                // Rok je na dan završetka: sat prije roka (rok prije 01:00 → ponoć, da se ne prelije u prethodni dan).
                // Rok u 00:00, ili 03:xx na dan proljetnog pomaka (02:xx ne postoji, ToUtc ga pomiče sat naprijed),
                // završava točno u trenutku roka, što je još na vrijeme (granica je uključiva, 7.1); u podacima ih nema.
                var dueTime = TimeOnly.Parse(seed.DueTime);
                var beforeDue = dueTime.Hour == 0 ? TimeOnly.MinValue : dueTime.AddHours(-1);
                time = beforeDue < time ? beforeDue : time;
            }
            return LocalTimeConverter.ToUtc(completedDay, time, zone);
        }

        var monday = LectureOccurrences.MondayOf(today);
        var day = today.AddDays(-daysAgo);
        if (day < monday)
        {
            day = monday;
        }
        return day == today ? nowUtc : LocalTimeConverter.ToUtc(day, EveningCompletion, zone);
    }
}
