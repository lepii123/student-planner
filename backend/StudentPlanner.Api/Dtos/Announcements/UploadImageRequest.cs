using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>
/// Tijelo POST /admin/announcements/{id}/image (multipart/form-data, polje "Image").
/// Veličinu i stvarni tip provjerava AnnouncementImageService (ImageFileRules).
/// </summary>
public sealed class UploadImageRequest
{
    [Required]
    public IFormFile? Image { get; set; }
}
