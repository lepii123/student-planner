using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Dashboard;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za dashboard u testovima.</summary>
public static class DashboardApi
{
    public const string Url = "/api/v1/dashboard";

    public static async Task<DashboardResponse> GetAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<DashboardResponse>(Url))!;

    /// <summary>Dan u tjednu današnjeg dana (Zagreb) kao Weekday rasporeda (ponedjeljak = 1).</summary>
    public static Weekday TodayWeekday() => (Weekday)(((int)SemesterApi.TodayInZagreb().DayOfWeek + 6) % 7 + 1);

    /// <summary>Današnji lokalni sat (Zagreb) kao UTC trenutak, za događaje „danas“.</summary>
    public static DateTime TodayAtUtc(int hour) => TimeZoneInfo.ConvertTimeToUtc(
        SemesterApi.TodayInZagreb().ToDateTime(new TimeOnly(hour, 0)),
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Zagreb"));
}
