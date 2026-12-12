using System.Net.Http.Json;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Announcements;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Pomoćne metode za obavijesti u testovima. Obavijesti su zajedničke svima, pa testovi čitanja
/// rade u vlastitoj (novoj) kategoriji i filtriraju po njoj.
/// </summary>
public static class AnnouncementApi
{
    public const string Url = "/api/v1/announcements";
    public const string AdminUrl = "/api/v1/admin/announcements";

    public static string AdminItemUrl(int id) => $"{AdminUrl}/{id}";

    public static SaveAnnouncementRequest Request(
        int categoryId, string title = "Obavijest", string summary = "Sažetak", string content = "Sadržaj") =>
        new(title, summary, content, categoryId);

    public static Task<HttpResponseMessage> PostAsync(HttpClient client, SaveAnnouncementRequest request) =>
        client.PostAsJsonAsync(AdminUrl, request);

    /// <summary>Nova skica kroz CMS (klijent mora biti Urednik ili Admin).</summary>
    public static async Task<AdminAnnouncementResponse> CreateAsync(
        HttpClient editor, int categoryId, string title = "Obavijest")
    {
        var response = await PostAsync(editor, Request(categoryId, title));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AdminAnnouncementResponse>())!;
    }

    public static Task<HttpResponseMessage> PublishAsync(HttpClient editor, int id) =>
        editor.PostAsync($"{AdminItemUrl(id)}/publish", null);

    public static Task<HttpResponseMessage> WithdrawAsync(HttpClient editor, int id) =>
        editor.PostAsync($"{AdminItemUrl(id)}/withdraw", null);

    /// <summary>Nova obavijest, odmah objavljena.</summary>
    public static async Task<AdminAnnouncementResponse> CreatePublishedAsync(
        HttpClient editor, int categoryId, string title = "Obavijest")
    {
        var created = await CreateAsync(editor, categoryId, title);
        var response = await PublishAsync(editor, created.Id);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AdminAnnouncementResponse>())!;
    }

    public static async Task<PagedResponse<AnnouncementListItemResponse>> ListAsync(HttpClient client, string query) =>
        (await client.GetFromJsonAsync<PagedResponse<AnnouncementListItemResponse>>(Url + query))!;

    public static async Task<PagedResponse<AdminAnnouncementListItemResponse>> AdminListAsync(
        HttpClient editor, string query) =>
        (await editor.GetFromJsonAsync<PagedResponse<AdminAnnouncementListItemResponse>>(AdminUrl + query))!;
}
