using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>Tablica Courses: veze, duljine, pravila raspona i indeks (UserId, SemesterId) iz 8.4.</summary>
public sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses", table =>
        {
            // Zadnja linija obrane; servis isto provjerava i vraća 400 s porukom uz polje.
            table.HasCheckConstraint("CK_Courses_Ects", "`Ects` BETWEEN 1 AND 30");
            table.HasCheckConstraint("CK_Courses_FinalGrade", "`FinalGrade` IS NULL OR `FinalGrade` BETWEEN 1 AND 5");
        });

        builder.Property(course => course.Name).HasMaxLength(100).IsRequired();
        builder.Property(course => course.Abbreviation).HasMaxLength(10);
        builder.Property(course => course.Color).HasMaxLength(7).IsRequired();

        builder.HasIndex(course => new { course.UserId, course.SemesterId });

        // D34: brisanje semestra briše i njegove kolegije.
        builder.HasOne<Semester>()
            .WithMany()
            .HasForeignKey(course => course.SemesterId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(course => course.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
