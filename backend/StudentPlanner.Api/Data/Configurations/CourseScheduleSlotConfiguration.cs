using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>Tablica CourseScheduleSlots: enumi kao tekst, pravilo EndTime > StartTime, kaskada s kolegijem.</summary>
public sealed class CourseScheduleSlotConfiguration : IEntityTypeConfiguration<CourseScheduleSlot>
{
    public void Configure(EntityTypeBuilder<CourseScheduleSlot> builder)
    {
        builder.ToTable("CourseScheduleSlots", table =>
        {
            // Zadnja linija obrane; servis isto provjerava i vraća 400 uz EndTime.
            table.HasCheckConstraint("CK_CourseScheduleSlots_Time", "`EndTime` > `StartTime`");
        });

        // D36: enumi se u bazi spremaju kao tekst ("Monday", "Lecture"), da se tablica može čitati
        // i da promjena redoslijeda u enumu ne pokvari postojeće retke.
        builder.Property(slot => slot.DayOfWeek).HasConversion<string>().HasMaxLength(10);
        builder.Property(slot => slot.Kind).HasConversion<string>().HasMaxLength(10);
        builder.Property(slot => slot.Recurrence).HasConversion<string>().HasMaxLength(10);
        builder.Property(slot => slot.Location).HasMaxLength(100);

        // 8.3: brisanje kolegija briše njegov raspored (a brisanje semestra kolegije, D34).
        builder.HasOne<Course>()
            .WithMany()
            .HasForeignKey(slot => slot.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
