using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Data.Configurations;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Jedinstven slug nove obavijesti iz naslova (D48, D49). Zajedničko CMS-u i demo podacima.
/// </summary>
public static class AnnouncementSlugs
{
    /// <summary>Prazan rezultat = od naslova nije moguće napraviti slug (nema slova ni brojki).</summary>
    public static string FromTitle(string title) => SlugRules.Slugify(title, AnnouncementConfiguration.SlugMaxLength);

    /// <summary>
    /// Slug iz naslova; zauzet dobiva nastavak -2, -3… Obavijesti može biti puno, pa se iz baze
    /// dohvaćaju samo slugovi koji bi mogli smetati: isti ili s nastavkom na istu osnovu. (Kad je
    /// osnova duga pa se za nastavak skraćuje, MakeUnique ionako provjeri i skraćene kandidate.)
    /// </summary>
    public static async Task<string> UniqueAsync(AppDbContext db, string title)
    {
        var baseSlug = FromTitle(title);
        // Skraćena osnova za nastavak je kraća od pune, pa se traži po njoj (najviše 6 znakova za "-99999").
        var prefix = baseSlug.Length > AnnouncementConfiguration.SlugMaxLength - 6
            ? baseSlug[..(AnnouncementConfiguration.SlugMaxLength - 6)]
            : baseSlug;
        var taken = await db.Announcements
            .Where(a => a.Slug.StartsWith(prefix))
            .Select(a => a.Slug)
            .ToListAsync();
        return SlugRules.MakeUnique(baseSlug, taken, AnnouncementConfiguration.SlugMaxLength);
    }
}
