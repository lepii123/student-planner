using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>Tablica Announcements: duljine, status kao tekst, jedinstveni slug, indeks za čitanje i veze (8.3, 8.4).</summary>
public sealed class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
{
    public void Configure(EntityTypeBuilder<Announcement> builder)
    {
        builder.Property(announcement => announcement.Title).HasMaxLength(200).IsRequired();
        builder.Property(announcement => announcement.Slug).HasMaxLength(220).IsRequired();
        builder.Property(announcement => announcement.Summary).HasMaxLength(300).IsRequired();
        // "text" (do 64 KB) umjesto varchar: dugačak varchar troši ograničenje veličine retka u MySQL-u.
        // Najveću duljinu sadržaja provjerava DTO (5.2).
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
