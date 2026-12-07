using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Courses;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za kolegije u testovima (pozivi kroz API, kao frontend).</summary>
public static class CourseApi
{
    public const string Url = "/api/v1/courses";

    public static SaveCourseRequest Request(
        int semesterId, string name = "Baze podataka", string? abbreviation = "BP",
        string color = "#6C5DD3", int ects = 6) =>
        new(name, abbreviation, color, ects, semesterId);

    public static async Task<CourseResponse> CreateAsync(HttpClient client, int semesterId, string name = "Baze podataka")
    {
        var response = await client.PostAsJsonAsync(Url, Request(semesterId, name));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CourseResponse>())!;
    }

    public static async Task<CourseResponse> GetAsync(HttpClient client, int id) =>
        (await client.GetFromJsonAsync<CourseResponse>($"{Url}/{id}"))!;

    public static async Task<IReadOnlyList<CourseResponse>> ListAsync(HttpClient client, int? semesterId = null) =>
        (await client.GetFromJsonAsync<List<CourseResponse>>(
            semesterId is null ? Url : $"{Url}?semesterId={semesterId}"))!;
}
