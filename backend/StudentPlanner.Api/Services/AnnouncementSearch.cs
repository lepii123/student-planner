using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Pretraga obavijesti (?search=, D64): tekst u naslovu, sažetku ili sadržaju. Ista je za čitanje i
/// za CMS. MySQL uspoređuje bez razlike velikih i malih slova i dijakritika (kolacija
/// utf8mb4_0900_ai_ci), pa "ucenje" nalazi i "učenje".
/// </summary>
public static class AnnouncementSearch
{
    public static IQueryable<Announcement> Apply(IQueryable<Announcement> announcements, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return announcements;
        }
        var text = search.Trim();
        return announcements.Where(a =>
            a.Title.Contains(text) || a.Summary.Contains(text) || a.Content.Contains(text));
    }
}
