using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za kategorije obavijesti u testovima.</summary>
public static class AnnouncementCategoryApi
{
    public const string Url = "/api/v1/announcement-categories";
    public const string AdminUrl = "/api/v1/admin/announcement-categories";

    /// <summary>Kategorije su zajedničke svim testovima, pa svaki test koristi jedinstven naziv.</summary>
    public static string NewName(string prefix = "Kategorija") => $"{prefix} {Guid.NewGuid().ToString("N")[..12]}";

    public static Task<HttpResponseMessage> PostAsync(HttpClient client, string name) =>
        client.PostAsJsonAsync(AdminUrl, new SaveCategoryRequest(name));

    public static async Task<AdminCategoryResponse> CreateAsync(HttpClient client, string? name = null)
    {
        var response = await PostAsync(client, name ?? NewName());
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AdminCategoryResponse>())!;
    }

    public static async Task<IReadOnlyList<AdminCategoryResponse>> AdminListAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<List<AdminCategoryResponse>>(AdminUrl))!;

    /// <summary>
    /// Obavijest u kategoriji, upisana izravno u bazu (bez API-ja), pa testovi kategorija ne ovise
    /// o CMS-u obavijesti (AnnouncementApi). Autor je novi Urednik.
    /// </summary>
    public static async Task AddAnnouncementAsync(IServiceProvider services, int categoryId)
    {
        var email = await TestUsers.CreateAsync(services, Roles.Editor);
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;
        db.Announcements.Add(new Announcement
        {
            AuthorId = (await db.Users.SingleAsync(u => u.Email == email)).Id,
            CategoryId = categoryId,
            Title = "Test",
            Slug = $"test-{Guid.NewGuid():N}",
            Summary = "Sažetak",
            Content = "Sadržaj",
            Status = AnnouncementStatus.Draft,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
        });
        await db.SaveChangesAsync();
    }
}
