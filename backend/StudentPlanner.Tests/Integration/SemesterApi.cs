using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Semesters;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za semestre u testovima (pozivi kroz API, kao frontend).</summary>
public static class SemesterApi
{
    public const string Url = "/api/v1/semesters";

    /// <summary>
    /// Bez datuma: budući semestar od 16 tjedana, 2 godine od danas (status "upcoming" bez obzira
    /// na to kad se testovi pokreću).
    /// </summary>
    public static async Task<SemesterResponse> CreateAsync(
        HttpClient client, string name = "Budući semestar", string? start = null, string? end = null)
    {
        if (start is null || end is null)
        {
            (start, end) = FutureDates();
        }
        var response = await client.PostAsJsonAsync(Url, Request(name, start, end));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<SemesterResponse>())!;
    }

    public static async Task<SemesterResponse> GetAsync(HttpClient client, int id) =>
        (await client.GetFromJsonAsync<SemesterResponse>($"{Url}/{id}"))!;

    public static async Task<IReadOnlyList<SemesterResponse>> ListAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<List<SemesterResponse>>(Url))!;

    public static SaveSemesterRequest Request(string name, string start, string end) =>
        new(name, DateOnly.Parse(start), DateOnly.Parse(end));

    /// <summary>Današnji dan u zoni korisnika (Europe/Zagreb), kao što ga računa API (UserClock).</summary>
    public static DateOnly TodayInZagreb() =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(
            DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Europe/Zagreb")));

    /// <summary>Semestar od 16 tjedana koji je počeo prije 30 dana — danas je sigurno "current".</summary>
    public static (string Start, string End) CurrentDates() => SixteenWeeksFrom(TodayInZagreb().AddDays(-30));

    /// <summary>Semestar od 16 tjedana koji počinje za yearsAhead godina — uvijek "upcoming".</summary>
    public static (string Start, string End) FutureDates(int yearsAhead = 2) =>
        SixteenWeeksFrom(TodayInZagreb().AddYears(yearsAhead));

    private static (string Start, string End) SixteenWeeksFrom(DateOnly start) =>
        (start.ToString("yyyy-MM-dd"), start.AddDays(111).ToString("yyyy-MM-dd"));
}
