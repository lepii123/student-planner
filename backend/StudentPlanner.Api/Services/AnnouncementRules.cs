using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Prijelazi statusa obavijesti (PLAN 8.2, D49): Draft → Published, Withdrawn → Published
/// (ponovna objava) i Published → Withdrawn. Sve ostalo je 409. Uređivanje i brisanje su
/// dopušteni u svakom statusu. Tko smije mijenjati: autor i Admin (D64).
/// </summary>
public static class AnnouncementRules
{
    public static bool CanPublish(AnnouncementStatus status) =>
        status is AnnouncementStatus.Draft or AnnouncementStatus.Withdrawn;

    public static bool CanWithdraw(AnnouncementStatus status) =>
        status == AnnouncementStatus.Published;

    /// <summary>
    /// Urednik mijenja (uređuje, objavljuje, povlači, briše, mijenja sliku) samo svoje obavijesti,
    /// Admin sve (D64). Tuđe obavijesti Urednik i dalje vidi u CMS-u.
    /// </summary>
    public static bool CanModify(string authorId, CmsUser user) =>
        user.IsAdmin || authorId == user.UserId;
}
