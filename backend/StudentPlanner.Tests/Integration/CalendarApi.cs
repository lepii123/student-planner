using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Dtos.Semesters;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za kalendar u testovima.</summary>
public static class CalendarApi
{
    public const string Url = "/api/v1/calendar";

    /// <summary>Semestar od ponedjeljka 5. 10. 2026. do nedjelje 24. 1. 2027. (16 tjedana).</summary>
    public const string SemesterStart = "2026-10-05";
    public const string SemesterEnd = "2027-01-24";

    public static Task<SemesterResponse> CreateSemesterAsync(HttpClient client) =>
        SemesterApi.CreateAsync(client, "Zimski semestar 2026./2027.", SemesterStart, SemesterEnd);

    public static async Task<CalendarResponse> GetAsync(HttpClient client, string from, string to) =>
        (await client.GetFromJsonAsync<CalendarResponse>($"{Url}?from={from}&to={to}"))!;
}
