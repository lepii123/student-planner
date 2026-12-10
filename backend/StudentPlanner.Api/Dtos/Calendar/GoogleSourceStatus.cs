using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Dtos.Calendar;

/// <summary>Stanje Google izvora u odgovoru kalendara (PLAN 9.2, 11.5). Kalendar nikad ne pada zbog Googlea.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<GoogleSourceStatus>))]
public enum GoogleSourceStatus
{
    [JsonStringEnumMemberName("ok")]
    Ok,

    /// <summary>Korisnik nije povezao račun (do Faze 6 uvijek ovo).</summary>
    [JsonStringEnumMemberName("notConnected")]
    NotConnected,

    /// <summary>Token opozvan ili istekao; treba ponovno povezati.</summary>
    [JsonStringEnumMemberName("needsReconnect")]
    NeedsReconnect,

    /// <summary>Google nedostupan, timeout ili rate limit.</summary>
    [JsonStringEnumMemberName("unavailable")]
    Unavailable,
}
