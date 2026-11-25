using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>Stupci koje dodajemo Identityjevoj tablici korisnika (AspNetUsers).</summary>
public sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.Property(user => user.DisplayName).HasMaxLength(100).IsRequired();
        builder.Property(user => user.TimeZoneId).HasMaxLength(64).IsRequired();
        // Zadane vrijednosti (IsActive = true, TimeZoneId) postavlja C# klasa, ne baza: kod bool
        // stupca s DB defaultom "true" EF ne bi mogao upisati "false" pri stvaranju korisnika.
    }
}
