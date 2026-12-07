using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Schedule;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za raspored kolegija u testovima (pozivi kroz API, kao frontend).</summary>
public static class ScheduleApi
{
    public static string Url(int courseId) => $"{CourseApi.Url}/{courseId}/schedule";

    public static string Url(int courseId, int slotId) => $"{Url(courseId)}/{slotId}";

    public static SaveScheduleSlotRequest Request(
        Weekday day = Weekday.Monday, string start = "10:15", string end = "12:00",
        ScheduleKind kind = ScheduleKind.Lecture,
        ScheduleRecurrence recurrence = ScheduleRecurrence.Weekly,
        string? location = "D-101") =>
        new(day, TimeOnly.Parse(start), TimeOnly.Parse(end), kind, recurrence, location);

    public static async Task<ScheduleSlotResponse> CreateAsync(
        HttpClient client, int courseId, SaveScheduleSlotRequest? request = null)
    {
        var response = await client.PostAsJsonAsync(Url(courseId), request ?? Request());
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ScheduleSlotResponse>())!;
    }

    public static async Task<IReadOnlyList<ScheduleSlotResponse>> ListAsync(HttpClient client, int courseId) =>
        (await client.GetFromJsonAsync<List<ScheduleSlotResponse>>(Url(courseId)))!;

    /// <summary>Kolegij spreman za termine: u zadanom semestru ili u novom (semestri se ne smiju preklapati).</summary>
    public static async Task<int> NewCourseAsync(HttpClient client, int? semesterId = null)
    {
        semesterId ??= (await SemesterApi.CreateAsync(client)).Id;
        return (await CourseApi.CreateAsync(client, semesterId.Value)).Id;
    }

    /// <summary>Dva kolegija istog korisnika u istom (novom) semestru.</summary>
    public static async Task<(int First, int Second)> TwoCoursesAsync(HttpClient client)
    {
        var semester = await SemesterApi.CreateAsync(client);
        return (await NewCourseAsync(client, semester.Id), await NewCourseAsync(client, semester.Id));
    }
}
