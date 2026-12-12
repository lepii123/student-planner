using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>Tablica Announcements: duljine, status kao tekst, jedinstveni slug, indeks za čitanje i veze (8.3, 8.4).</summary>
public sealed class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
{
    public const int TitleMaxLength = 200;
    public const int SlugMaxLength = 220;
    public const int SummaryMaxLength = 300;

    public void Configure(EntityTypeBuilder<Announcement> builder)
    {
        builder.Property(announcement => announcement.Title).HasMaxLength(TitleMaxLength).IsRequired();
        builder.Property(announcement => announcement.Slug).HasMaxLength(SlugMaxLength).IsRequired();
        builder.Property(announcement => announcement.Summary).HasMaxLength(SummaryMaxLength).IsRequired();
        // "text" (do 64 KB) umjesto varchar: dugačak varchar troši ograničenje veličine retka u MySQL-u.
        // DTO dopušta najviše 10 000 znakova; i s 4 bajta po znaku (utf8mb4) to je 40 KB, pa stane.
        builder.Property(announcement => announcement.Content).HasColumnType("text").IsRequired();
        builder.Property(announcement => announcement.ImagePath).HasMaxLength(100);

        // Enum kao tekst, kao kod zadataka i događaja (D37).
        builder.Property(announcement => announcement.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(announcement => announcement.Slug).IsUnique();

        // Studenti čitaju objavljene, najnovije prve (8.4).
        builder.HasIndex(announcement => new { announcement.Status, announcement.PublishedAtUtc });

        // 8.3: kategorija s obavijestima se ne briše. Servis vraća 409; Restrict je zadnja linija obrane.
        builder.HasOne(announcement => announcement.Category)
            .WithMany()
            .HasForeignKey(announcement => announcement.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Korisnici se ne brišu (Admin ih samo deaktivira, 10.2), pa obavijest uvijek ima autora.
        builder.HasOne(announcement => announcement.Author)
            .WithMany()
            .HasForeignKey(announcement => announcement.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
