using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>Tablica Semesters: vlasnik, duljine i pravilo EndDate &gt; StartDate i u bazi.</summary>
public sealed class SemesterConfiguration : IEntityTypeConfiguration<Semester>
{
    public void Configure(EntityTypeBuilder<Semester> builder)
    {
        builder.ToTable("Semesters", table =>
            // Zadnja linija obrane; servis isto provjerava i vraća 400 s porukom uz polje.
            table.HasCheckConstraint("CK_Semesters_EndAfterStart", "`EndDate` > `StartDate`"));

        builder.Property(semester => semester.Name).HasMaxLength(100).IsRequired();

        // Brisanjem korisnika brišu se i njegovi semestri. (Indeks na UserId dolazi uz FK.)
        builder.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(semester => semester.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
