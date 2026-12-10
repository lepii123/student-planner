namespace StudentPlanner.Api.Services;

/// <summary>
/// Lokalni datum i vrijeme u zoni korisnika → UTC (PLAN 7.5). Raspored i rokovi su lokalni, pa
/// se pretvaraju za svaki dan posebno: 10:00 ostaje 10:00 i nakon promjene računanja vremena.
/// </summary>
public static class LocalTimeConverter
{
    /// <summary>
    /// Trenutak u UTC-u. Dva rubna slučaja promjene vremena:
    /// - vrijeme koje ne postoji (proljeće, 02:00–03:00 se preskače) pomiče se za sat unaprijed
    ///   (točno za zone kojima se sat pomiče za 1 h, kao Europe/Zagreb; za rijetke zone s pomakom
    ///   od 30 min rezultat je i dalje valjan trenutak, samo pola sata kasniji);
    /// - vrijeme koje se dogodi dvaput (jesen, 02:00–03:00) uzima prvo pojavljivanje (ljetno).
    /// </summary>
    public static DateTime ToUtc(DateOnly date, TimeOnly time, TimeZoneInfo zone)
    {
        var local = date.ToDateTime(time, DateTimeKind.Unspecified);
        if (zone.IsInvalidTime(local))
        {
            local = local.AddHours(1);
        }

        if (zone.IsAmbiguousTime(local))
        {
            // Ponuđeni pomaci su standardni i ljetni; prvo pojavljivanje je s većim (ljetnim).
            var firstOffset = zone.GetAmbiguousTimeOffsets(local).Max();
            return DateTime.SpecifyKind(local - firstOffset, DateTimeKind.Utc);
        }

        return TimeZoneInfo.ConvertTimeToUtc(local, zone);
    }
}
