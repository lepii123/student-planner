using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data.Converters;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data;

/// <summary>
/// EF Core "sesija" s bazom: popis tablica (DbSet) i praćenje promjena do SaveChanges().
/// Nasljeđuje IdentityDbContext, koji sam dodaje tablice korisnika i uloga (AspNetUsers, AspNetRoles, …).
/// Registrira se kao scoped — jedna instanca po HTTP zahtjevu.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Identity tablice — mora biti prvo
        // Sve IEntityTypeConfiguration klase iz Data/Configurations/.
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Odluka D20: Oracleov driver DATE/TIME čita kao DateTime/TimeSpan, pa pretvorbu radi EF.
        // Konvencija vrijedi automatski za svako DateOnly/TimeOnly svojstvo (i nullable)
        // u svim entitetima — ne konfigurira se ručno po entitetu.
        configurationBuilder.Properties<DateOnly>()
            .HaveConversion<DateOnlyConverter>()
            .HaveColumnType("date");
        configurationBuilder.Properties<TimeOnly>()
            .HaveConversion<TimeOnlyConverter>()
            .HaveColumnType("time");

        // Odluka D27: svaki DateTime (trenutak, …AtUtc) čita se iz baze kao UTC.
        configurationBuilder.Properties<DateTime>()
            .HaveConversion<UtcDateTimeConverter>();
    }

    public DbSet<Semester> Semesters => Set<Semester>();

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<CourseScheduleSlot> CourseScheduleSlots => Set<CourseScheduleSlot>();

    public DbSet<TaskItem> TaskItems => Set<TaskItem>();

    public DbSet<Subtask> Subtasks => Set<Subtask>();

    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();

    public DbSet<AnnouncementCategory> AnnouncementCategories => Set<AnnouncementCategory>();

    public DbSet<Announcement> Announcements => Set<Announcement>();

    public DbSet<GoogleCalendarConnection> GoogleCalendarConnections => Set<GoogleCalendarConnection>();
}
