using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Čitanje obavijesti (PLAN 9.2, O11, D49, D50): studenti vide samo objavljene. Svaki test radi u
/// vlastitoj kategoriji, jer su obavijesti zajedničke svim testovima.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class AnnouncementEndpointsTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Student_SeesOnlyPublished_ThenNotAfterWithdraw()
    {
        // "Gotovo kada" iz Faze 5: Urednik objavi, student vidi; povuče, nestane.
        var (editor, category) = await EditorWithCategoryAsync();
        var student = await TestUsers.LoggedInClientAsync(factory);
        var draft = await AnnouncementApi.CreateAsync(editor, category.Id, "Skica");
        var published = await AnnouncementApi.CreatePublishedAsync(editor, category.Id, "Objavljena");

        var list = await AnnouncementApi.ListAsync(student, $"?category={category.Slug}");
        Assert.Equal([published.Id], list.Items.Select(a => a.Id));
        Assert.Equal(HttpStatusCode.NotFound, (await student.GetAsync($"{AnnouncementApi.Url}/{draft.Slug}")).StatusCode);

        (await AnnouncementApi.WithdrawAsync(editor, published.Id)).EnsureSuccessStatusCode();

        Assert.Empty((await AnnouncementApi.ListAsync(student, $"?category={category.Slug}")).Items);
        Assert.Equal(HttpStatusCode.NotFound,
            (await student.GetAsync($"{AnnouncementApi.Url}/{published.Slug}")).StatusCode);
    }

    [Fact]
    public async Task GetBySlug_Published_ReturnsContentAndAuthor()
    {
        var (editor, category) = await EditorWithCategoryAsync();
        var created = await AnnouncementApi.CreateAsync(editor, category.Id, "Rok za upis");
        (await editor.PutAsJsonAsync(AnnouncementApi.AdminItemUrl(created.Id), AnnouncementApi.Request(
            category.Id, "Rok za upis", "Kratko", "Prvi red\nDrugi red"))).EnsureSuccessStatusCode();
        (await AnnouncementApi.PublishAsync(editor, created.Id)).EnsureSuccessStatusCode();
        var student = await TestUsers.LoggedInClientAsync(factory);

        var announcement = (await student.GetFromJsonAsync<AnnouncementResponse>($"{AnnouncementApi.Url}/{created.Slug}"))!;

        Assert.Equal(("Rok za upis", "Kratko", "Prvi red\nDrugi red"),
            (announcement.Title, announcement.Summary, announcement.Content));
        Assert.Equal((category.Name, category.Slug, "Test " + Roles.Editor),
            (announcement.CategoryName, announcement.CategorySlug, announcement.AuthorName));
        Assert.True(announcement.PublishedAtUtc > DateTime.UtcNow.AddMinutes(-1));
    }

    [Fact]
    public async Task List_NewestFirst_Paged()
    {
        var (editor, category) = await EditorWithCategoryAsync();
        var first = await AnnouncementApi.CreatePublishedAsync(editor, category.Id, "Prva");
        var second = await AnnouncementApi.CreatePublishedAsync(editor, category.Id, "Druga");
        var third = await AnnouncementApi.CreatePublishedAsync(editor, category.Id, "Treća");
        var student = await TestUsers.LoggedInClientAsync(factory);

        var page1 = await AnnouncementApi.ListAsync(student, $"?category={category.Slug}&pageSize=2");
        var page2 = await AnnouncementApi.ListAsync(student, $"?category={category.Slug}&pageSize=2&page=2");

        Assert.Equal([third.Id, second.Id], page1.Items.Select(a => a.Id));
        Assert.Equal([first.Id], page2.Items.Select(a => a.Id));
        Assert.Equal((3, 2, 2), (page1.TotalCount, page2.Page, page2.PageSize));
        Assert.Equal(category.Name, page1.Items[0].CategoryName);
    }

    [Fact]
    public async Task List_UnknownCategory_EmptyPage()
    {
        var student = await TestUsers.LoggedInClientAsync(factory);

        var list = await AnnouncementApi.ListAsync(student, "?category=ne-postoji-" + Guid.NewGuid().ToString("N"));

        Assert.Empty(list.Items);
        Assert.Equal(0, list.TotalCount);
    }

    [Theory]
    [InlineData("?page=0")]
    [InlineData("?pageSize=101")]
    public async Task List_InvalidPaging_Returns400(string query)
    {
        var student = await TestUsers.LoggedInClientAsync(factory);

        var response = await student.GetAsync(AnnouncementApi.Url + query);

        Assert.NotEmpty(await ProblemAssert.ValidationErrorsAsync(response));
    }

    [Fact]
    public async Task GetBySlug_Unknown_Returns404()
    {
        var student = await TestUsers.LoggedInClientAsync(factory);

        var response = await student.GetAsync($"{AnnouncementApi.Url}/ne-postoji-{Guid.NewGuid():N}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>
    /// Najnovija je globalno (obavijesti su zajedničke), pa test ovisi o tome da integracijski testovi
    /// idu jedan za drugim (IntegrationCollection) i koriste stvarni sat: ništa se ne objavi između
    /// naše objave i čitanja dashboarda, a demo obavijesti su objavljene u prošlosti.
    /// </summary>
    [Fact]
    public async Task Dashboard_ShowsLatestPublished()
    {
        var (editor, category) = await EditorWithCategoryAsync();
        await AnnouncementApi.CreatePublishedAsync(editor, category.Id, "Starija");
        var latest = await AnnouncementApi.CreatePublishedAsync(editor, category.Id, "Najnovija");
        await AnnouncementApi.CreateAsync(editor, category.Id, "Skica poslije"); // skica se ne prikazuje
        var student = await TestUsers.LoggedInClientAsync(factory);

        var dashboard = await DashboardApi.GetAsync(student);

        Assert.Equal((latest.Id, "Najnovija", latest.Slug),
            (dashboard.LatestAnnouncement?.Id, dashboard.LatestAnnouncement?.Title, dashboard.LatestAnnouncement?.Slug));
    }

    [Fact]
    public async Task Endpoints_WithoutLogin_Return401()
    {
        var client = factory.CreateApiClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(AnnouncementApi.Url)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync($"{AnnouncementApi.Url}/nesto")).StatusCode);
    }

    private async Task<(HttpClient Editor, AdminCategoryResponse Category)> EditorWithCategoryAsync()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        return (editor, await AnnouncementCategoryApi.AddAsync(factory.Services));
    }
}
