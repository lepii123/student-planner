using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Data.Configurations;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>CMS obavijesti (PLAN 9.2, 10.2, D49, D50): samo Urednik i Admin, svi statusi.</summary>
[Collection(IntegrationCollection.Name)]
public sealed class AdminAnnouncementEndpointsTests(TestWebApplicationFactory factory)
{
    [Theory]
    [InlineData(Roles.Editor)]
    [InlineData(Roles.Admin)]
    public async Task Create_DraftWithSlugAndAuthor(string role)
    {
        var client = await TestUsers.LoggedInClientAsync(factory, role);
        var category = await AnnouncementCategoryApi.CreateAsync(client);
        var title = "Upisi u ljetni semestar " + Guid.NewGuid().ToString("N")[..6];

        var response = await AnnouncementApi.PostAsync(client, AnnouncementApi.Request(
            category.Id, "  " + title + "  ", "  Sažetak  ", "  Sadržaj\nu dva reda  "));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<AdminAnnouncementResponse>())!;
        Assert.Equal(AnnouncementApi.AdminItemUrl(created.Id), response.Headers.Location?.AbsolutePath);
        Assert.Equal((title, "Sažetak", "Sadržaj\nu dva reda"), (created.Title, created.Summary, created.Content));
        Assert.Equal(title.ToLowerInvariant().Replace(' ', '-'), created.Slug);
        Assert.Equal((AnnouncementStatus.Draft, (DateTime?)null), (created.Status, created.PublishedAtUtc));
        Assert.Equal((category.Id, category.Name, "Test " + role),
            (created.CategoryId, created.CategoryName, created.AuthorName));
    }

    [Fact]
    public async Task Create_SameTitle_GetsSuffix_AndUpdateKeepsSlug()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);
        var title = "Isti naslov " + Guid.NewGuid().ToString("N")[..6];
        var first = await AnnouncementApi.CreateAsync(editor, category.Id, title);
        var second = await AnnouncementApi.CreateAsync(editor, category.Id, title);

        var response = await editor.PutAsJsonAsync(
            AnnouncementApi.AdminItemUrl(second.Id), AnnouncementApi.Request(category.Id, "Potpuno novi naslov"));

        Assert.Equal(first.Slug + "-2", second.Slug);
        var updated = (await response.Content.ReadFromJsonAsync<AdminAnnouncementResponse>())!;
        Assert.Equal(("Potpuno novi naslov", second.Slug), (updated.Title, updated.Slug));
    }

    [Fact]
    public async Task Create_InvalidFields_Returns400WithAllErrors()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);

        var response = await AnnouncementApi.PostAsync(editor, AnnouncementApi.Request(999_999, "!!!"));

        var errors = await ProblemAssert.ValidationErrorsAsync(response);
        Assert.Equal(["CategoryId", "Title"], errors.Keys.Order());
    }

    [Theory]
    [InlineData("ab", "Sažetak", "Sadržaj")]       // naslov kraći od 3 znaka
    [InlineData("  ab  ", "Sažetak", "Sadržaj")]   // ... i bez razmaka na rubovima
    [InlineData("Naslov", "", "Sadržaj")]          // obavezni sažetak
    [InlineData("Naslov", "Sažetak", "   ")]       // obavezan sadržaj
    public async Task Create_MissingOrShortFields_Returns400(string title, string summary, string content)
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);

        var response = await AnnouncementApi.PostAsync(editor, AnnouncementApi.Request(category.Id, title, summary, content));

        Assert.NotEmpty(await ProblemAssert.ValidationErrorsAsync(response));
    }

    [Fact]
    public async Task Create_TooLongTitle_Returns400()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);
        var title = new string('a', AnnouncementConfiguration.TitleMaxLength + 1);

        var response = await AnnouncementApi.PostAsync(editor, AnnouncementApi.Request(category.Id, title));

        Assert.Equal(["Title"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Update_InvalidFields_Returns400AndKeepsAnnouncement()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);
        var announcement = await AnnouncementApi.CreateAsync(editor, category.Id, "Izvorni naslov");
        var url = AnnouncementApi.AdminItemUrl(announcement.Id);

        var response = await editor.PutAsJsonAsync(url, AnnouncementApi.Request(999_999, "!!!"));

        Assert.Equal(["CategoryId", "Title"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys.Order());
        var unchanged = (await editor.GetFromJsonAsync<AdminAnnouncementResponse>(url))!;
        Assert.Equal(("Izvorni naslov", category.Id), (unchanged.Title, unchanged.CategoryId));
    }

    [Fact]
    public async Task Create_TooLongContent_Returns400()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);
        var content = new string('a', SaveAnnouncementRequest.ContentMaxLength + 1);

        var response = await AnnouncementApi.PostAsync(editor, AnnouncementApi.Request(category.Id, content: content));

        Assert.Equal(["Content"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Create_MaxLengthContentWithMultibyteCharacters_Saved()
    {
        // 10 000 znakova po 4 bajta (emoji je 2 UTF-16 znaka, pa 5 000 emojija) stane u stupac "text".
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);
        var content = string.Concat(Enumerable.Repeat("😀", SaveAnnouncementRequest.ContentMaxLength / 2));

        var response = await AnnouncementApi.PostAsync(editor, AnnouncementApi.Request(category.Id, content: content));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(content, (await response.Content.ReadFromJsonAsync<AdminAnnouncementResponse>())!.Content);
    }

    [Fact]
    public async Task StatusTransitions_PublishWithdrawRepublish_AndConflicts()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);
        var draft = await AnnouncementApi.CreateAsync(editor, category.Id);

        Assert.Equal(HttpStatusCode.Conflict, (await AnnouncementApi.WithdrawAsync(editor, draft.Id)).StatusCode);

        var published = await StatusAsync(await AnnouncementApi.PublishAsync(editor, draft.Id));
        Assert.Equal(AnnouncementStatus.Published, published.Status);
        Assert.NotNull(published.PublishedAtUtc);
        Assert.Equal(HttpStatusCode.Conflict, (await AnnouncementApi.PublishAsync(editor, draft.Id)).StatusCode);

        var withdrawn = await StatusAsync(await AnnouncementApi.WithdrawAsync(editor, draft.Id));
        Assert.Equal((AnnouncementStatus.Withdrawn, published.PublishedAtUtc), (withdrawn.Status, withdrawn.PublishedAtUtc));
        Assert.Equal(HttpStatusCode.Conflict, (await AnnouncementApi.WithdrawAsync(editor, draft.Id)).StatusCode);

        var republished = await StatusAsync(await AnnouncementApi.PublishAsync(editor, draft.Id));
        Assert.Equal(AnnouncementStatus.Published, republished.Status);
        Assert.True(republished.PublishedAtUtc > published.PublishedAtUtc); // svaka objava postavlja vrijeme (D49)
    }

    [Fact]
    public async Task Conflict_IsProblemDetails()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var draft = await AnnouncementApi.CreateAsync(editor, (await AnnouncementCategoryApi.CreateAsync(editor)).Id);

        var response = await AnnouncementApi.WithdrawAsync(editor, draft.Id);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task OtherEditor_CanEditAndDelete_AnyStatus()
    {
        var author = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(author);
        var announcement = await AnnouncementApi.CreatePublishedAsync(author, category.Id);
        var otherEditor = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);

        var updated = await otherEditor.PutAsJsonAsync(
            AnnouncementApi.AdminItemUrl(announcement.Id), AnnouncementApi.Request(category.Id, "Ispravljeno"));
        var deleted = await otherEditor.DeleteAsync(AnnouncementApi.AdminItemUrl(announcement.Id));

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(AnnouncementStatus.Published, (await updated.Content.ReadFromJsonAsync<AdminAnnouncementResponse>())!.Status);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await author.GetAsync(AnnouncementApi.AdminItemUrl(announcement.Id))).StatusCode);
    }

    [Fact]
    public async Task AdminList_AllStatuses_RecentlyChangedFirst_FilterByStatus()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);
        var draft = await AnnouncementApi.CreateAsync(editor, category.Id, "Skica");
        var published = await AnnouncementApi.CreatePublishedAsync(editor, category.Id, "Objavljena");
        var withdrawn = await AnnouncementApi.CreatePublishedAsync(editor, category.Id, "Povučena");
        (await AnnouncementApi.WithdrawAsync(editor, withdrawn.Id)).EnsureSuccessStatusCode();

        var all = await AnnouncementApi.AdminListAsync(editor, $"?category={category.Slug}");
        var drafts = await AnnouncementApi.AdminListAsync(editor, $"?category={category.Slug}&status=draft");

        Assert.Equal([withdrawn.Id, published.Id, draft.Id], all.Items.Select(a => a.Id));
        Assert.Equal(AnnouncementStatus.Withdrawn, all.Items[0].Status);
        Assert.Equal([draft.Id], drafts.Items.Select(a => a.Id));
    }

    [Fact]
    public async Task AdminList_UnknownCategory_EmptyPage()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);

        var list = await AnnouncementApi.AdminListAsync(editor, "?category=ne-postoji-" + Guid.NewGuid().ToString("N")[..8]);

        Assert.Equal(0, list.TotalCount);
        Assert.Empty(list.Items);
    }

    [Fact]
    public async Task AdminList_InvalidStatus_Returns400()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);

        var response = await editor.GetAsync(AnnouncementApi.AdminUrl + "?status=archived");

        Assert.NotEmpty(await ProblemAssert.ValidationErrorsAsync(response));
    }

    [Fact]
    public async Task UnknownId_Returns404()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);
        var url = AnnouncementApi.AdminItemUrl(999_999);

        Assert.Equal(HttpStatusCode.NotFound, (await editor.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await editor.PutAsJsonAsync(url, AnnouncementApi.Request(category.Id))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await editor.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await AnnouncementApi.PublishAsync(editor, 999_999)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await AnnouncementApi.WithdrawAsync(editor, 999_999)).StatusCode);
    }

    [Fact]
    public async Task CategoryWithAnnouncement_CannotBeDeleted()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);
        var announcement = await AnnouncementApi.CreateAsync(editor, category.Id);
        var categoryUrl = $"{AnnouncementCategoryApi.AdminUrl}/{category.Id}";

        Assert.Equal(HttpStatusCode.Conflict, (await editor.DeleteAsync(categoryUrl)).StatusCode);

        (await editor.DeleteAsync(AnnouncementApi.AdminItemUrl(announcement.Id))).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.NoContent, (await editor.DeleteAsync(categoryUrl)).StatusCode);
    }

    [Fact]
    public async Task AsStudent_Returns403_AndChangesNothing()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.CreateAsync(editor);
        var draft = await AnnouncementApi.CreateAsync(editor, category.Id);
        var student = await TestUsers.LoggedInClientAsync(factory);
        var url = AnnouncementApi.AdminItemUrl(draft.Id);

        var responses = new[]
        {
            await student.GetAsync(AnnouncementApi.AdminUrl),
            await student.GetAsync(url),
            await AnnouncementApi.PostAsync(student, AnnouncementApi.Request(category.Id)),
            await student.PutAsJsonAsync(url, AnnouncementApi.Request(category.Id, "Promijenjeno")),
            await student.DeleteAsync(url),
            await AnnouncementApi.PublishAsync(student, draft.Id),
            await AnnouncementApi.WithdrawAsync(student, draft.Id),
        };

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        var unchanged = (await editor.GetFromJsonAsync<AdminAnnouncementResponse>(url))!;
        Assert.Equal((draft.Title, AnnouncementStatus.Draft), (unchanged.Title, unchanged.Status));
    }

    [Fact]
    public async Task WithoutLogin_Returns401()
    {
        var client = factory.CreateApiClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(AnnouncementApi.AdminUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await AnnouncementApi.PostAsync(client, AnnouncementApi.Request(1))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.PutAsJsonAsync(AnnouncementApi.AdminItemUrl(1), AnnouncementApi.Request(1))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.DeleteAsync(AnnouncementApi.AdminItemUrl(1))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await AnnouncementApi.PublishAsync(client, 1)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await AnnouncementApi.WithdrawAsync(client, 1)).StatusCode);
    }

    private static async Task<AdminAnnouncementResponse> StatusAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<AdminAnnouncementResponse>())!;
    }
}
