using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data;

namespace StudentPlanner.Api.Services;

/// <summary>
/// "Danas" u vremenskoj zoni korisnika (AppUser.TimeZoneId, zadano Europe/Zagreb). Lokalni datum
/// je važan za pravila koja ovise o danu: status semestra (D32), a kasnije "kasni" i "hitno" (7.2).
/// </summary>
public sealed class UserClock(AppDbContext db, TimeProvider timeProvider, ILogger<UserClock> logger)
{
    private const string DefaultTimeZoneId = "Europe/Zagreb";

    public async Task<DateOnly> TodayAsync(string userId) =>
        DateOnly.FromDateTime(await NowAsync(userId));

    /// <summary>Lokalni datum i vrijeme korisnika (Kind = Unspecified), npr. za "kasni" (7.2).</summary>
    public async Task<DateTime> NowAsync(string userId) => NowIn(await ZoneAsync(userId));

    /// <summary>Lokalno "sada" u već učitanoj zoni (bez novog upita u bazu).</summary>
    public DateTime NowIn(TimeZoneInfo zone) => TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), zone).DateTime;

    /// <summary>Vremenska zona korisnika, npr. za pretvorbu lokalnog rasporeda u UTC (7.5).</summary>
    public async Task<TimeZoneInfo> ZoneAsync(string userId)
    {
        var timeZoneId = await db.Users
            .Where(user => user.Id == userId)
            .Select(user => user.TimeZoneId)
            .SingleOrDefaultAsync() ?? DefaultTimeZoneId;

        return FindZone(timeZoneId);
    }

    // Postavke spremaju samo valjanu zonu (TimeZoneRules, D61), ali zona može postati neispravna
    // izvana (ručni upis u bazu, drugi server bez te zone). To ne smije srušiti zahtjev (500):
    // zapisuje se upozorenje i koristi zadana zona.
    private TimeZoneInfo FindZone(string timeZoneId)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        // NotFound: zona ne postoji; Invalid: podaci o zoni na računalu su oštećeni.
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            logger.LogWarning("Neispravna vremenska zona {TimeZoneId}; koristi se {Default}.", timeZoneId, DefaultTimeZoneId);
            return TimeZoneInfo.FindSystemTimeZoneById(DefaultTimeZoneId);
        }
    }
}
