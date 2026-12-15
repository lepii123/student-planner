using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Pretraga obavijesti ?search= (D64): naslov, sažetak ili sadržaj, bez razlike velikih i malih slova
/// i dijakritika. Čitanje i dalje vraća samo objavljene. Svaki test radi u vlastitoj kategoriji.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class AnnouncementSearchTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Search_MatchesTitleSummaryOrContent_OnlyPublished()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.AddAsync(factory.Services);
        var word = "Pojam" + Guid.NewGuid().ToString("N")[..8];
        var inTitle = await PublishAsync(editor, category.Id, $"Naslov {word}", "Sažetak", "Sadržaj");
        var inSummary = await PublishAsync(editor, category.Id, "Naslov", $"Sažetak {word}", "Sadržaj");
        var inContent = await PublishAsync(editor, category.Id, "Naslov", "Sažetak", $"Sadržaj\n{word}");
        await PublishAsync(editor, category.Id, "Bez pojma", "Sažetak", "Sadržaj");
        await AnnouncementApi.CreateAsync(editor, category.Id, $"Skica {word}"); // skica se ne čita
        var student = await TestUsers.LoggedInClientAsync(factory);

        var found = await AnnouncementApi.ListAsync(student, $"?category={category.Slug}&search={word.ToLowerInvariant()}");

        Assert.Equal([inContent, inSummary, inTitle], found.Items.Select(a => a.Id));
        Assert.Equal(3, found.TotalCount);
    }

    [Fact]
    public async Task Search_IgnoresDiacritics()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.AddAsync(factory.Services);
        var id = await PublishAsync(editor, category.Id, "Savjeti za učenje", "Sažetak", "Sadržaj");

        var found = await AnnouncementApi.ListAsync(editor, $"?category={category.Slug}&search=UCENJE");

        Assert.Equal([id], found.Items.Select(a => a.Id));
    }

    [Fact]
    public async Task Search_NoMatch_ReturnsEmptyPage()
    {
        var student = await TestUsers.LoggedInClientAsync(factory);

        var found = await AnnouncementApi.ListAsync(student, $"?search=nepostoji{Guid.NewGuid():N}");

        Assert.Empty(found.Items);
        Assert.Equal(0, found.TotalCount);
    }

    [Fact]
    public async Task AdminSearch_FindsAllStatuses()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.AddAsync(factory.Services);
        var word = "Cms" + Guid.NewGuid().ToString("N")[..8];
        var draft = await AnnouncementApi.CreateAsync(editor, category.Id, $"Skica {word}");
        await AnnouncementApi.CreateAsync(editor, category.Id, "Druga skica");

        var found = await AnnouncementApi.AdminListAsync(editor, $"?category={category.Slug}&search={word}");

        Assert.Equal([draft.Id], found.Items.Select(a => a.Id));
    }

    [Fact]
    public async Task Search_TooLong_Returns400()
    {
        var student = await TestUsers.LoggedInClientAsync(factory);

        var response = await student.GetAsync($"{AnnouncementApi.Url}?search={new string('a', 101)}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Search", (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    private static async Task<int> PublishAsync(
        HttpClient editor, int categoryId, string title, string summary, string content)
    {
        var response = await AnnouncementApi.PostAsync(editor, AnnouncementApi.Request(categoryId, title, summary, content));
        response.EnsureSuccessStatusCode();
        var id = (await response.Content.ReadFromJsonAsync<AdminAnnouncementResponse>())!.Id;
        (await AnnouncementApi.PublishAsync(editor, id)).EnsureSuccessStatusCode();
        return id;
    }
}
