using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>Tablica CalendarEvents: duljine, kategorija kao tekst, pravilo raspona, indeks (UserId, StartAtUtc) i veze (8.3, 8.4).</summary>
public sealed class CalendarEventConfiguration : IEntityTypeConfiguration<CalendarEvent>
{
    public void Configure(EntityTypeBuilder<CalendarEvent> builder)
    {
        builder.ToTable("CalendarEvents", table =>
        {
            // Zadnja linija obrane; servis isto provjerava i vraća 400 uz EndAtUtc.
            table.HasCheckConstraint("CK_CalendarEvents_Range", "`EndAtUtc` > `StartAtUtc`");
        });

        builder.Property(calendarEvent => calendarEvent.Title).HasMaxLength(200).IsRequired();
        builder.Property(calendarEvent => calendarEvent.Description).HasMaxLength(2000);
        builder.Property(calendarEvent => calendarEvent.Location).HasMaxLength(100);

        // Enum kao tekst, kao kod zadataka i rasporeda (D36, D37).
        builder.Property(calendarEvent => calendarEvent.Category).HasConversion<string>().HasMaxLength(20);

        // Kalendar traži događaje korisnika u rasponu datuma (GET /calendar, 4.2).
        builder.HasIndex(calendarEvent => new { calendarEvent.UserId, calendarEvent.StartAtUtc });

        // 8.3: brisanje kolegija događaje ne briše, nego im postavlja CourseId = null.
        builder.HasOne(calendarEvent => calendarEvent.Course)
            .WithMany()
            .HasForeignKey(calendarEvent => calendarEvent.CourseId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(calendarEvent => calendarEvent.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
