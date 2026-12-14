using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Dtos.Integrations;

/// <summary>Stanje veze u odgovoru GET /integrations/google; nazivi kao u sources.google (PLAN 9.2, D57).</summary>
[JsonConverter(typeof(JsonStringEnumConverter<GoogleConnectionState>))]
public enum GoogleConnectionState
{
    [JsonStringEnumMemberName("notConnected")]
    NotConnected,

    [JsonStringEnumMemberName("connected")]
    Connected,

    /// <summary>Google je odbio refresh token (opozvan ili istekao); treba ponovno povezati.</summary>
    [JsonStringEnumMemberName("needsReconnect")]
    NeedsReconnect,
}
