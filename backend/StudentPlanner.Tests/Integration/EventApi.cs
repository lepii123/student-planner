using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Events;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za vlastite događaje u testovima (pozivi kroz API, kao frontend).</summary>
public static class EventApi
{
    public const string Url = "/api/v1/events";

    /// <summary>Utorak 15. 12. 2026. 17:00–18:30 UTC (DateTime s Kind = Utc šalje se s "Z").</summary>
    public static SaveEventRequest Request(
        string title = "Trening",
        EventCategory category = EventCategory.SportHealth,
        DateTime? start = null,
        DateTime? end = null,
        int? courseId = null,
        string? description = null,
        string? location = null)
    {
        var startAt = start ?? new DateTime(2026, 12, 15, 17, 0, 0, DateTimeKind.Utc);
        return new SaveEventRequest(
            title, description, category, startAt, end ?? startAt.AddMinutes(90), courseId, location);
    }

    public static async Task<EventResponse> CreateAsync(HttpClient client, SaveEventRequest? request = null)
    {
        var response = await client.PostAsJsonAsync(Url, request ?? Request());
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<EventResponse>())!;
    }

    public static async Task<EventResponse> GetAsync(HttpClient client, int id) =>
        (await client.GetFromJsonAsync<EventResponse>($"{Url}/{id}"))!;
}
