namespace StudentPlanner.Api.Services;

/// <summary>Pravila za vremensku zonu profila (D61).</summary>
public static class TimeZoneRules
{
    /// <summary>Kao stupac AppUser.TimeZoneId.</summary>
    public const int MaxIdLength = 64;

    /// <summary>
    /// Zona je valjana ako je IANA id (npr. "Europe/Zagreb", "UTC") koji postoji na serveru.
    /// Windows id ("Central Europe Standard Time") se odbija iako ga .NET na Windowsu pronađe:
    /// frontend (Intl) i drugi operacijski sustavi razumiju samo IANA.
    /// </summary>
    public static bool IsValid(string timeZoneId) =>
        !string.IsNullOrWhiteSpace(timeZoneId)
        && timeZoneId.Length <= MaxIdLength
        && TimeZoneInfo.TryConvertIanaIdToWindowsId(timeZoneId, out _)
        && TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out _);
}
