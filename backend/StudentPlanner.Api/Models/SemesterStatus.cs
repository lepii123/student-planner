using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Models;

/// <summary>
/// Status semestra izračunat iz datuma i današnjeg dana (D32); ne sprema se u bazu.
/// U JSON-u je tekst ("upcoming"/"current"/"ended"), ne broj (D33) — atribut na enumu vrijedi
/// svugdje: odgovori API-ja, testovi i OpenAPI dokument.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<SemesterStatus>))]
public enum SemesterStatus
{
    /// <summary>Početak je u budućnosti.</summary>
    [JsonStringEnumMemberName("upcoming")]
    Upcoming,

    /// <summary>Danas je između prvog i zadnjeg dana nastave (uključivo).</summary>
    [JsonStringEnumMemberName("current")]
    Current,

    /// <summary>Zadnji dan nastave je prošao.</summary>
    [JsonStringEnumMemberName("ended")]
    Ended,
}
