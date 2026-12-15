using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Announcements;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Slika uz obavijest (PLAN 10.3, D53): postavljanje (nova zamjenjuje staru) i uklanjanje.
/// Promjena slike je izmjena obavijesti, pa pomiče UpdatedAtUtc i smiju je samo autor i Admin (D64).
/// </summary>
public sealed class AnnouncementImageService(
    AppDbContext db,
    AnnouncementImageStorage storage,
    AdminAnnouncementService adminService,
    TimeProvider timeProvider)
{
    /// <summary>Ključ greške uz polje forme (isti kao svojstvo u UploadImageRequest).</summary>
    public const string ImageField = nameof(UploadImageRequest.Image);

    public async Task<ServiceResult<AdminAnnouncementResponse>> SetAsync(
        int id, CmsUser user, Stream content, long length)
    {
        var announcement = await db.Announcements.SingleOrDefaultAsync(a => a.Id == id);
        if (announcement is null)
        {
            return ServiceResult<AdminAnnouncementResponse>.NotFound();
        }
        if (!AnnouncementRules.CanModify(announcement.AuthorId, user))
        {
            return ServiceResult<AdminAnnouncementResponse>.Forbidden();
        }
        if (length == 0)
        {
            return Invalid("Image file is empty.");
        }
        if (length > ImageFileRules.MaxBytes)
        {
            return Invalid("Image must be at most 2 MB.");
        }

        // Tip po prvim bajtovima; ti bajtovi se zatim upišu na početak datoteke (stream ne vraćamo).
        var header = new byte[ImageFileRules.HeaderLength];
        var read = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
        var extension = ImageFileRules.DetectExtension(header.AsSpan(0, read));
        if (extension is null)
        {
            return Invalid("Image must be a JPEG, PNG or WebP file.");
        }

        var oldFileName = announcement.ImagePath;
        var newFileName = await storage.SaveAsync(header.AsMemory(0, read), content, extension);
        announcement.ImagePath = newFileName;
        announcement.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        try
        {
            await db.SaveChangesAsync();
        }
        catch
        {
            storage.Delete(newFileName); // baza nije spremljena: nova datoteka ne smije ostati
            throw;
        }
        storage.Delete(oldFileName);
        return await adminService.GetAsync(id);
    }

    /// <summary>Uklanja sliku; obavijest bez slike je također uspjeh (ishod je isti).</summary>
    public async Task<ServiceResult> RemoveAsync(int id, CmsUser user)
    {
        var announcement = await db.Announcements.SingleOrDefaultAsync(a => a.Id == id);
        if (announcement is null)
        {
            return ServiceResult.NotFound();
        }
        if (!AnnouncementRules.CanModify(announcement.AuthorId, user))
        {
            return ServiceResult.Forbidden();
        }
        if (announcement.ImagePath is { } fileName)
        {
            announcement.ImagePath = null;
            announcement.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
            await db.SaveChangesAsync();
            storage.Delete(fileName);
        }
        return ServiceResult.Ok();
    }

    private static ServiceResult<AdminAnnouncementResponse> Invalid(string message) =>
        ServiceResult<AdminAnnouncementResponse>.Invalid(ImageField, message);
}
