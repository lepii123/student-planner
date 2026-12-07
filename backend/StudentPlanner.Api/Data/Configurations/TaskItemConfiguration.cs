using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>Tablica TaskItems: duljine, enumi kao tekst, pravila, indeks (UserId, DueDate) i veze (8.3, 8.4).</summary>
public sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("TaskItems", table =>
        {
            // Zadnja linija obrane; servis i atributi isto provjeravaju i vraćaju 400 uz polje.
            table.HasCheckConstraint("CK_TaskItems_EstimatedMinutes",
                "`EstimatedMinutes` IS NULL OR `EstimatedMinutes` BETWEEN 1 AND 10000");
            table.HasCheckConstraint("CK_TaskItems_DueTime", "`DueTime` IS NULL OR `DueDate` IS NOT NULL");
        });

        builder.Property(task => task.Title).HasMaxLength(200).IsRequired();
        builder.Property(task => task.Description).HasMaxLength(2000);

        // Enumi kao tekst, kao u rasporedu (D36, D37).
        builder.Property(task => task.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(task => task.Priority).HasConversion<string>().HasMaxLength(20);
        builder.Property(task => task.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(task => new { task.UserId, task.DueDate });

        // 8.3: brisanje kolegija zadatke ne briše, nego im postavlja CourseId = null.
        builder.HasOne(task => task.Course)
            .WithMany()
            .HasForeignKey(task => task.CourseId)
            .OnDelete(DeleteBehavior.SetNull);

        // 8.3: brisanje zadatka briše podzadatke.
        builder.HasMany(task => task.Subtasks)
            .WithOne()
            .HasForeignKey(subtask => subtask.TaskItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(task => task.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
