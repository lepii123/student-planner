using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Courses;
using StudentPlanner.Api.Dtos.Grades;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za ocjene u testovima.</summary>
public static class GradeApi
{
    public const string SummaryUrl = "/api/v1/grades/summary";

    public static string GradeUrl(int courseId) => $"{CourseApi.Url}/{courseId}/grade";

    public static Task<HttpResponseMessage> SetAsync(HttpClient client, int courseId, int? grade) =>
        client.PutAsJsonAsync(GradeUrl(courseId), new SaveGradeRequest(grade));

    /// <summary>Kolegij s ECTS-om i (neobavezno) ocjenom, kroz API kao frontend.</summary>
    public static async Task<CourseResponse> CourseAsync(
        HttpClient client, int semesterId, string name, int ects, int? grade)
    {
        var response = await client.PostAsJsonAsync(CourseApi.Url, CourseApi.Request(semesterId, name, ects: ects));
        response.EnsureSuccessStatusCode();
        var course = (await response.Content.ReadFromJsonAsync<CourseResponse>())!;
        if (grade is not null)
        {
            (await SetAsync(client, course.Id, grade)).EnsureSuccessStatusCode();
        }
        return course;
    }

    public static async Task<GradeSummaryResponse> SummaryAsync(HttpClient client, int? semesterId = null) =>
        (await client.GetFromJsonAsync<GradeSummaryResponse>(
            semesterId is null ? SummaryUrl : $"{SummaryUrl}?semesterId={semesterId}"))!;
}
