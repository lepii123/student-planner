namespace StudentPlanner.Api.Extensions;

public static class TimeOnlyExtensions
{
    /// <summary>
    /// Vrijeme bez sekundi (10:15:42.9 → 10:15). Rokovi i raspored su na minutu (9.3: "HH:mm"),
    /// a stupac TIME u MySQL-u dijelove sekunde ZAOKRUŽUJE: 23:59:59.9 bi postalo 24:00:00, koje
    /// TimeOnly ne može pročitati, pa bi svako čitanje tog retka bacilo iznimku (500).
    /// </summary>
    public static TimeOnly TruncateToMinutes(this TimeOnly time) => new(time.Hour, time.Minute);
}
