using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>
/// Tablica AnnouncementCategories: jedinstveni naziv i slug te tri početne kategorije (PLAN 8.1).
/// Kao uloge (RoleConfiguration), početne kategorije dolaze kroz migraciju (HasData) s fiksnim Id-om.
/// </summary>
public sealed class AnnouncementCategoryConfiguration : IEntityTypeConfiguration<AnnouncementCategory>
{
    public const int NameMaxLength = 50;
    public const int SlugMaxLength = 60;

    public void Configure(EntityTypeBuilder<AnnouncementCategory> builder)
    {
        builder.Property(category => category.Name).HasMaxLength(NameMaxLength).IsRequired();
        builder.Property(category => category.Slug).HasMaxLength(SlugMaxLength).IsRequired();

        // Zadnja linija obrane; servis isto provjerava i vraća 400 uz Name.
        // (Collation utf8mb4_0900_ai_ci: usporedba ne razlikuje velika i mala slova ni dijakritike.)
        builder.HasIndex(category => category.Name).IsUnique();
        builder.HasIndex(category => category.Slug).IsUnique();

        builder.HasData(
            new AnnouncementCategory { Id = 1, Name = "Obavijesti", Slug = "obavijesti" },
            new AnnouncementCategory { Id = 2, Name = "Savjeti za učenje", Slug = "savjeti-za-ucenje" },
            new AnnouncementCategory { Id = 3, Name = "Rokovi i upisi", Slug = "rokovi-i-upisi" });
    }
}
