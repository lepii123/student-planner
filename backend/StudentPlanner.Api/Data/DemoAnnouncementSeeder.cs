using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Data;

/// <summary>
/// Demo obavijesti demo Urednika (D50): nekoliko objavljenih i jedna skica, da stranica obavijesti
/// i traka na dashboardu imaju što prikazati. Samo u razvoju, uz demo korisnike (D23), i samo ako
/// demo Urednik još nema nijednu obavijest — postojeće se nikad ne mijenjaju ni ne dupliraju.
/// </summary>
public static class DemoAnnouncementSeeder
{
    public const string EditorEmail = "urednik@studentplanner.hr";

    /// <summary>DaysAgo = prije koliko dana je objavljena; null = skica.</summary>
    public sealed record AnnouncementSeed(string CategorySlug, string Title, string Summary, string Content, int? DaysAgo);

    public static readonly AnnouncementSeed[] Announcements =
    [
        new("obavijesti", "Dobro došli u StudentPlanner",
            "Kratki pregled: kolegiji, rokovi, kalendar i ocjene na jednom mjestu.",
            "Prvo napravi semestar i dodaj kolegije s rasporedom predavanja.\n\n" +
            "Zatim upiši rokove zadataka i ispita. Dashboard ti svaki dan pokazuje što je hitno, " +
            "koliko je dana do idućeg ispita i kako ti ide ovaj tjedan.",
            DaysAgo: 10),
        new("savjeti-za-ucenje", "Kako rasporediti učenje pred ispitni rok",
            "Podijeli gradivo na manje dijelove i planiraj ih unaprijed, a ne zadnju večer.",
            "1. Za svaki ispit procijeni koliko sati učenja treba.\n" +
            "2. Podijeli to na blokove od 1–2 sata i upiši ih kao događaje u kalendar.\n" +
            "3. Ostavi zadnja dva dana za ponavljanje, ne za novo gradivo.\n\n" +
            "Mali, redoviti koraci gotovo uvijek pobijede jedno veliko učenje u noći prije ispita.",
            DaysAgo: 6),
        new("rokovi-i-upisi", "Podsjetnik: rokovi za prijavu ispita",
            "Ispite prijavi na vrijeme i odmah upiši datum u aplikaciju.",
            "Prijava ispita obično se zatvara nekoliko dana prije samog roka.\n\n" +
            "Kad prijaviš ispit, dodaj ga kao zadatak vrste \"Ispit\" s datumom, pa će se pojaviti " +
            "u odbrojavanju na dashboardu.",
            DaysAgo: 2),
        new("savjeti-za-ucenje", "Pauze su dio učenja",
            "Kratke pauze pomažu da gradivo ostane u glavi.",
            "Nakon 50 minuta učenja napravi pauzu od 10 minuta: ustani, prošeći, popij vode.",
            DaysAgo: null),
    ];

    /// <summary>Poziva se pri pokretanju, nakon demo korisnika; greška se samo zapiše u log (D23).</summary>
    public static async Task TrySeedAsync(IServiceProvider services)
    {
        var options = services.GetRequiredService<IConfiguration>()
            .GetSection(DemoUserOptions.SectionName).Get<DemoUserOptions>() ?? new DemoUserOptions();
        if (!options.Enabled)
        {
            return;
        }

        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DemoAnnouncementSeeder));
        try
        {
            if (await SeedAsync(services))
            {
                logger.LogInformation("Demo obavijesti su stvorene za {Email}.", EditorEmail);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Demo obavijesti nisu stvorene.");
        }
    }

    /// <summary>Stvara obavijesti ako demo Urednik postoji i nema nijednu; vraća je li išta stvoreno.</summary>
    public static async Task<bool> SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var nowUtc = scope.ServiceProvider.GetRequiredService<TimeProvider>().GetUtcNow().UtcDateTime;

        var editorId = await db.Users.Where(u => u.Email == EditorEmail).Select(u => u.Id).SingleOrDefaultAsync();
        if (editorId is null || await db.Announcements.AnyAsync(a => a.AuthorId == editorId))
        {
            return false;
        }

        var categoryIds = await db.AnnouncementCategories.ToDictionaryAsync(c => c.Slug, c => c.Id);

        // Sve ili ništa: ako nešto pukne na pola, idući pokušaj kreće od praznog.
        await using var transaction = await db.Database.BeginTransactionAsync();
        foreach (var seed in Announcements)
        {
            // Ako je početna kategorija obrisana, obavijest ide u prvu postojeću.
            var categoryId = categoryIds.GetValueOrDefault(seed.CategorySlug, categoryIds.Values.Min());
            var publishedAt = seed.DaysAgo is { } days ? nowUtc.AddDays(-days) : (DateTime?)null;
            db.Announcements.Add(new Announcement
            {
                AuthorId = editorId,
                CategoryId = categoryId,
                Title = seed.Title,
                // Spremanje jedne po jedne: idući slug vidi prethodne (isti naslov dobije -2).
                Slug = await AnnouncementSlugs.UniqueAsync(db, seed.Title),
                Summary = seed.Summary,
                Content = seed.Content,
                Status = publishedAt is null ? AnnouncementStatus.Draft : AnnouncementStatus.Published,
                PublishedAtUtc = publishedAt,
                CreatedAtUtc = publishedAt ?? nowUtc,
                UpdatedAtUtc = publishedAt ?? nowUtc,
            });
            await db.SaveChangesAsync();
        }
        await transaction.CommitAsync();
        return true;
    }
}
