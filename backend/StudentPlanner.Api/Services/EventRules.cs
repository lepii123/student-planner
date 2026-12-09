namespace StudentPlanner.Api.Services;

/// <summary>
/// Pravila za vrijeme vlastitog događaja (PLAN 8.1, D42), bez baze, da se mogu testirati unit
/// testovima. Ključevi grešaka su nazivi polja u zahtjevu (StartAtUtc / EndAtUtc).
/// </summary>
public static class EventRules
{
    /// <summary>Najdulje trajanje jednog događaja; dulje je gotovo sigurno krivo upisan datum (D42).</summary>
    public static readonly TimeSpan MaxDuration = TimeSpan.FromDays(14);

    /// <summary>Raspon godina; čuva MySQL od vrijednosti koje ne podržava (npr. 0001-01-01).</summary>
    public const int MinYear = 2000;

    public const int MaxYear = 2100;

    private const string StartField = "StartAtUtc";
    private const string EndField = "EndAtUtc";

    /// <summary>
    /// Trenutak u UTC-u bez sekundi, ili null ako vrijeme nema oznaku zone. JSON "…Z" daje
    /// Kind = Utc, "…+01:00" Kind = Local (već pretvoreno u zonu servera), a bez oznake
    /// Unspecified — tada se ne zna je li 17:00 po UTC-u ili po Zagrebu, pa se ne pogađa.
    /// </summary>
    public static DateTime? ToUtcMinute(DateTime value) =>
        value.Kind == DateTimeKind.Unspecified ? null : TruncateToMinute(value.ToUniversalTime());

    /// <summary>
    /// Sve greške za početak i kraj odjednom: oznaka zone, raspon godina, kraj poslije početka
    /// i najviše 14 dana trajanja. Provjerava se nakon odbacivanja sekundi, jer se to sprema.
    /// </summary>
    public static Dictionary<string, string[]> Validate(DateTime start, DateTime end)
    {
        var errors = new Dictionary<string, string[]>();
        var startUtc = CheckMoment(start, StartField, errors);
        var endUtc = CheckMoment(end, EndField, errors);
        if (startUtc is null || endUtc is null)
        {
            return errors;
        }

        if (endUtc <= startUtc)
        {
            errors[EndField] = ["End must be after start."];
        }
        else if (endUtc - startUtc > MaxDuration)
        {
            errors[EndField] = [$"An event can last at most {MaxDuration.Days} days."];
        }
        return errors;
    }

    private static DateTime? CheckMoment(DateTime value, string field, Dictionary<string, string[]> errors)
    {
        var utc = ToUtcMinute(value);
        if (utc is null)
        {
            errors[field] = ["Time must include a time zone offset (e.g. Z or +01:00)."];
            return null;
        }
        if (utc.Value.Year is < MinYear or > MaxYear)
        {
            errors[field] = [$"Time must be between years {MinYear} and {MaxYear}."];
            return null;
        }
        return utc;
    }

    private static DateTime TruncateToMinute(DateTime utc) =>
        new(utc.Ticks - utc.Ticks % TimeSpan.TicksPerMinute, DateTimeKind.Utc);
}
