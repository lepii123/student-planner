using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Data.Configurations;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Kategorije obavijesti (PLAN 8.1, 8.3, D48). Zajedničke su svima, pa nema filtra po UserId;
/// tko ih smije mijenjati određuje [Authorize(Roles)] na kontroleru, ne servis.
/// - naziv ima 2–50 znakova nakon uklanjanja razmaka na rubovima i jedinstven je (400 uz Name);
/// - slug nastaje iz naziva pri stvaranju i ne mijenja se pri preimenovanju;
/// - kategorija s obavijestima se ne briše (409).
/// </summary>
public sealed class AnnouncementCategoryService(AppDbContext db)
{
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync() =>
        await db.AnnouncementCategories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Slug))
            .ToListAsync();

    public async Task<IReadOnlyList<AdminCategoryResponse>> GetAllForAdminAsync()
    {
        var categories = await db.AnnouncementCategories.OrderBy(c => c.Name).ToListAsync();
        // Broj obavijesti po kategoriji jednim upitom (kao broj kolegija po semestru u SemesterService).
        var counts = await db.Announcements
            .GroupBy(a => a.CategoryId)
            .Select(group => new { CategoryId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count);

        return categories.Select(c => ToAdminResponse(c, counts.GetValueOrDefault(c.Id))).ToList();
    }

    public async Task<ServiceResult<AdminCategoryResponse>> GetAsync(int id)
    {
        var category = await db.AnnouncementCategories.SingleOrDefaultAsync(c => c.Id == id);
        return category is null
            ? ServiceResult<AdminCategoryResponse>.NotFound()
            : ServiceResult<AdminCategoryResponse>.Ok(await AdminResponseAsync(category));
    }

    public async Task<ServiceResult<AdminCategoryResponse>> CreateAsync(SaveCategoryRequest request)
    {
        var name = request.Name.Trim();
        if (await ValidateNameAsync(name, exceptId: null) is { } invalid)
        {
            return invalid;
        }

        var category = new AnnouncementCategory { Name = name, Slug = await UniqueSlugAsync(name) };
        db.AnnouncementCategories.Add(category);
        if (!await TrySaveAsync())
        {
            return DuplicateName();
        }
        return ServiceResult<AdminCategoryResponse>.Ok(ToAdminResponse(category, announcementCount: 0));
    }

    /// <summary>Mijenja samo naziv; slug ostaje isti (D48).</summary>
    public async Task<ServiceResult<AdminCategoryResponse>> UpdateAsync(int id, SaveCategoryRequest request)
    {
        var category = await db.AnnouncementCategories.SingleOrDefaultAsync(c => c.Id == id);
        if (category is null)
        {
            return ServiceResult<AdminCategoryResponse>.NotFound();
        }
        var name = request.Name.Trim();
        if (await ValidateNameAsync(name, exceptId: id) is { } invalid)
        {
            return invalid;
        }

        category.Name = name;
        if (!await TrySaveAsync())
        {
            return DuplicateName();
        }
        return ServiceResult<AdminCategoryResponse>.Ok(await AdminResponseAsync(category));
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var category = await db.AnnouncementCategories.SingleOrDefaultAsync(c => c.Id == id);
        if (category is null)
        {
            return ServiceResult.NotFound();
        }
        if (await db.Announcements.AnyAsync(a => a.CategoryId == id))
        {
            return ServiceResult.Conflict("Category has announcements and cannot be deleted.");
        }

        db.AnnouncementCategories.Remove(category);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // --- pomoćne metode ---

    private async Task<AdminCategoryResponse> AdminResponseAsync(AnnouncementCategory category) =>
        ToAdminResponse(category, await db.Announcements.CountAsync(a => a.CategoryId == category.Id));

    private static AdminCategoryResponse ToAdminResponse(AnnouncementCategory category, int announcementCount) =>
        new(category.Id, category.Name, category.Slug, announcementCount);

    /// <summary>
    /// Naziv (već bez razmaka na rubovima) ima 2–50 znakova, barem jedno slovo ili brojku (inače
    /// nema sluga) i ne postoji u drugoj kategoriji. Usporedba u bazi, kao i jedinstveni indeks,
    /// ide prema collationu (utf8mb4_0900_ai_ci): ne razlikuje velika i mala slova ni dijakritike,
    /// pa je "Savjeti za ucenje" isto što i "Savjeti za učenje" (oba bi dala isti slug).
    /// exceptId = kategorija koja se uređuje.
    /// </summary>
    private async Task<ServiceResult<AdminCategoryResponse>?> ValidateNameAsync(string name, int? exceptId)
    {
        if (name.Length < 2)
        {
            return ServiceResult<AdminCategoryResponse>.Invalid(
                nameof(SaveCategoryRequest.Name), "Name must be at least 2 characters long.");
        }
        if (SlugRules.Slugify(name, AnnouncementCategoryConfiguration.SlugMaxLength).Length == 0)
        {
            return ServiceResult<AdminCategoryResponse>.Invalid(
                nameof(SaveCategoryRequest.Name), "Name must contain at least one letter or digit.");
        }
        if (await db.AnnouncementCategories.AnyAsync(c => c.Id != exceptId && c.Name == name))
        {
            return DuplicateName();
        }
        return null;
    }

    private static ServiceResult<AdminCategoryResponse> DuplicateName() =>
        ServiceResult<AdminCategoryResponse>.Invalid(
            nameof(SaveCategoryRequest.Name), "A category with this name already exists.");

    /// <summary>
    /// Sprema promjene; false kad jedinstveni indeks odbije naziv ili slug jer je istovremeni
    /// zahtjev s istim nazivom prošao provjeru prije nas (tada 400 umjesto 500, kao kod registracije).
    /// Rijedak slučaj: dva različita naziva s istim slugom ("Rokovi!" i "Rokovi?") u isto vrijeme
    /// također dobiju poruku o istom nazivu; ponovni pokušaj tada dobije slug s nastavkom -2.
    /// </summary>
    private async Task<bool> TrySaveAsync()
    {
        try
        {
            await db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex) when (MySqlErrors.IsDuplicateKey(ex))
        {
            return false;
        }
    }

    /// <summary>Slug iz naziva; ako je zauzet (npr. "Rokovi!" i "Rokovi?"), dobiva nastavak -2, -3…</summary>
    private async Task<string> UniqueSlugAsync(string name)
    {
        var baseSlug = SlugRules.Slugify(name, AnnouncementCategoryConfiguration.SlugMaxLength);
        // Kategorija je malo (desetak), pa je najjednostavnije dohvatiti sve postojeće slugove.
        var taken = await db.AnnouncementCategories.Select(c => c.Slug).ToListAsync();
        return SlugRules.MakeUnique(baseSlug, taken, AnnouncementCategoryConfiguration.SlugMaxLength);
    }
}
