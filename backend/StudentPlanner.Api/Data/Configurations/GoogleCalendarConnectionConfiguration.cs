using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>Tablica GoogleCalendarConnections: jedna veza po korisniku, status kao tekst (8.1, 8.4).</summary>
public sealed class GoogleCalendarConnectionConfiguration : IEntityTypeConfiguration<GoogleCalendarConnection>
{
    // Zaštićeni refresh token je Base64Url zapis zaglavlja, ključa i enkriptiranog tokena (~300 znakova);
    // 2000 ostavlja dovoljno mjesta i za dulje tokene.
    public const int EncryptedRefreshTokenMaxLength = 2000;

    public void Configure(EntityTypeBuilder<GoogleCalendarConnection> builder)
    {
        builder.ToTable("GoogleCalendarConnections");

        builder.Property(connection => connection.GoogleEmail).HasMaxLength(256).IsRequired();
        builder.Property(connection => connection.EncryptedRefreshToken)
            .HasMaxLength(EncryptedRefreshTokenMaxLength)
            .IsRequired();

        // Enum kao tekst, kao kod ostalih entiteta (D36, D37).
        builder.Property(connection => connection.Status).HasConversion<string>().HasMaxLength(20);

        // 8.4: najviše jedna Google veza po korisniku.
        builder.HasIndex(connection => connection.UserId).IsUnique();

        builder.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(connection => connection.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
