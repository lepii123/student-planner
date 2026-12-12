using System.ComponentModel.DataAnnotations;
using StudentPlanner.Api.Data.Configurations;

namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>
/// Tijelo POST /admin/announcements i PUT /admin/announcements/{id}. Sadržaj je običan tekst s
/// prelascima redova (D49). Naslov bez razmaka na rubovima mora imati barem 3 znaka i slovo ili
/// brojku (zbog sluga), a kategorija mora postojati — to provjerava servis (400 uz polje).
/// Status se ovdje ne šalje: nova obavijest je uvijek skica, a objavljuje se zasebnim pozivom.
/// </summary>
public sealed record SaveAnnouncementRequest(
    [Required, StringLength(AnnouncementConfiguration.TitleMaxLength)] string Title,
    [Required, StringLength(AnnouncementConfiguration.SummaryMaxLength)] string Summary,
    [Required, StringLength(SaveAnnouncementRequest.ContentMaxLength)] string Content,
    [Required] int? CategoryId)
{
    /// <summary>Stane u stupac "text" i s višebajtnim znakovima (AnnouncementConfiguration).</summary>
    public const int ContentMaxLength = 10_000;
}
