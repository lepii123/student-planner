using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Announcements;

/// <summary>Upit GET /admin/announcements: kao za čitanje, uz filtar statusa (?status=draft).</summary>
public sealed class AdminAnnouncementFilter : AnnouncementFilter
{
    public AnnouncementStatus? Status { get; init; }
}
