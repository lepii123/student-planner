using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Vlasništvo obavijesti u CMS-u (D64): Urednik mijenja samo svoje obavijesti, Admin sve. Tuđu
/// obavijest Urednik vidi (popis i detalj), ali svaka izmjena daje 403 i ništa ne mijenja.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class AnnouncementOwnershipTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Create_ReturnsAuthorId()
    {
        var (editor, editorId) = await TestUsers.LoggedInWithIdAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.AddAsync(factory.Services);

        var created = await AnnouncementApi.CreateAsync(editor, category.Id);
        var listed = await AnnouncementApi.AdminListAsync(editor, $"?category={category.Slug}");

        Assert.Equal(editorId, created.AuthorId);
        Assert.Equal(editorId, listed.Items.Single().AuthorId);
    }

    [Fact]
    public async Task OtherEditor_CanRead_ButEveryChangeReturns403()
    {
        var author = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.AddAsync(factory.Services);
        var announcement = await AnnouncementApi.CreatePublishedAsync(author, category.Id, "Tuđa obavijest");
        var otherEditor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var url = AnnouncementApi.AdminItemUrl(announcement.Id);

        Assert.Equal(HttpStatusCode.OK, (await otherEditor.GetAsync(url)).StatusCode);
        var changes = new[]
        {
            await otherEditor.PutAsJsonAsync(url, AnnouncementApi.Request(category.Id, "Promijenjeno")),
            await AnnouncementApi.WithdrawAsync(otherEditor, announcement.Id),
            await TestImages.UploadAsync(otherEditor, announcement.Id, TestImages.Png()),
            await otherEditor.DeleteAsync(TestImages.ImageUrl(announcement.Id)),
            await otherEditor.DeleteAsync(url),
        };

        Assert.All(changes, r =>
        {
            Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode);
            Assert.Equal("application/problem+json", r.Content.Headers.ContentType?.MediaType);
        });
        var unchanged = (await author.GetFromJsonAsync<AdminAnnouncementResponse>(url))!;
        Assert.Equal(("Tuđa obavijest", AnnouncementStatus.Published, (string?)null),
            (unchanged.Title, unchanged.Status, unchanged.ImageUrl));
    }

    [Fact]
    public async Task OtherEditor_CannotPublishDraft()
    {
        var author = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var draft = await AnnouncementApi.CreateAsync(author, (await AnnouncementCategoryApi.AddAsync(factory.Services)).Id);
        var otherEditor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);

        var response = await AnnouncementApi.PublishAsync(otherEditor, draft.Id);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var unchanged = (await author.GetFromJsonAsync<AdminAnnouncementResponse>(AnnouncementApi.AdminItemUrl(draft.Id)))!;
        Assert.Equal(AnnouncementStatus.Draft, unchanged.Status);
    }

    [Fact]
    public async Task Admin_CanChangeAndDelete_EditorsAnnouncement()
    {
        var author = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.AddAsync(factory.Services);
        var announcement = await AnnouncementApi.CreatePublishedAsync(author, category.Id);
        var admin = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var url = AnnouncementApi.AdminItemUrl(announcement.Id);

        var updated = await admin.PutAsJsonAsync(url, AnnouncementApi.Request(category.Id, "Ispravljeno"));
        var withdrawn = await AnnouncementApi.WithdrawAsync(admin, announcement.Id);
        var image = await TestImages.UploadAsync(admin, announcement.Id, TestImages.Png());
        var deleted = await admin.DeleteAsync(url);

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withdrawn.StatusCode);
        Assert.Equal(HttpStatusCode.OK, image.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await author.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task MissingAnnouncement_Returns404_Before403()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);

        var response = await editor.DeleteAsync(AnnouncementApi.AdminItemUrl(999_999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
