using System.ComponentModel.DataAnnotations;
using StudentPlanner.Api.Data.Configurations;

namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>
/// Tijelo POST /admin/announcement-categories i PUT /admin/announcement-categories/{id}.
/// Atribut ograničava sirovi unos; najmanju duljinu (2), jedinstvenost i to da se od naziva može
/// napraviti slug provjerava servis nad nazivom bez razmaka na rubovima (400 uz Name).
/// </summary>
public sealed record SaveCategoryRequest(
    [Required, StringLength(AnnouncementCategoryConfiguration.NameMaxLength)] string Name);
