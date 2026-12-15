using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Kategorije obavijesti (PLAN 8.1, 8.3, 9.2, 10.2, D48, D64): čitanje za sve prijavljene, CMS
/// popis Urednik i Admin, a izmjene samo Admin.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class AnnouncementCategoryEndpointsTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task List_AsStudent_HasSeededCategories()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var categories = (await client.GetFromJsonAsync<List<CategoryResponse>>(AnnouncementCategoryApi.Url))!;

        Assert.Contains(categories, c => c is { Name: "Obavijesti", Slug: "obavijesti" });
        Assert.Contains(categories, c => c is { Name: "Savjeti za učenje", Slug: "savjeti-za-ucenje" });
        Assert.Contains(categories, c => c is { Name: "Rokovi i upisi", Slug: "rokovi-i-upisi" });
    }

    [Fact]
    public async Task Create_AsAdmin_Returns201WithSlug()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var name = "Učenje " + Guid.NewGuid().ToString("N")[..8];

        var response = await AnnouncementCategoryApi.PostAsync(client, "  " + name + "  ");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<AdminCategoryResponse>())!;
        Assert.Equal((name, name.ToLowerInvariant().Replace('č', 'c').Replace(' ', '-'), 0),
            (created.Name, created.Slug, created.AnnouncementCount));
        Assert.Equal($"{AnnouncementCategoryApi.AdminUrl}/{created.Id}", response.Headers.Location?.AbsolutePath);
        Assert.Contains(
            (await client.GetFromJsonAsync<List<CategoryResponse>>(AnnouncementCategoryApi.Url))!,
            c => c.Id == created.Id);
    }

    [Fact]
    public async Task Create_SameSlugDifferentName_GetsSuffix()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var name = AnnouncementCategoryApi.NewName("Rokovi");

        var first = await AnnouncementCategoryApi.CreateAsync(client, name + "!");
        var second = await AnnouncementCategoryApi.CreateAsync(client, name + "?");

        Assert.Equal(first.Slug + "-2", second.Slug);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("  a  ")] // nakon uklanjanja razmaka ostaje 1 znak
    [InlineData("!!")]
    public async Task Create_InvalidName_Returns400(string name)
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);

        var response = await AnnouncementCategoryApi.PostAsync(client, name);

        Assert.Equal(["Name"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Create_TooLongName_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);

        var response = await AnnouncementCategoryApi.PostAsync(client, new string('a', 51));

        Assert.Equal(["Name"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Create_DuplicateNameIgnoringCase_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var existing = await AnnouncementCategoryApi.CreateAsync(client);

        var response = await AnnouncementCategoryApi.PostAsync(client, existing.Name.ToUpperInvariant());

        Assert.Equal(["Name"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Create_DuplicateNameIgnoringDiacritics_Returns400()
    {
        // Collation baze ne razlikuje dijakritike: "ucenje" je isti naziv kao "učenje" (D48).
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var existing = await AnnouncementCategoryApi.CreateAsync(client, AnnouncementCategoryApi.NewName("Učenje"));

        var response = await AnnouncementCategoryApi.PostAsync(client, existing.Name.Replace('č', 'c'));

        Assert.Equal(["Name"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Update_RenamesAndKeepsSlug()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var category = await AnnouncementCategoryApi.CreateAsync(client);
        var newName = AnnouncementCategoryApi.NewName("Novo ime");

        var response = await client.PutAsJsonAsync(
            $"{AnnouncementCategoryApi.AdminUrl}/{category.Id}", new SaveCategoryRequest(newName));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = (await response.Content.ReadFromJsonAsync<AdminCategoryResponse>())!;
        Assert.Equal((newName, category.Slug), (updated.Name, updated.Slug));
    }

    [Fact]
    public async Task Update_SameNameOnItself_Allowed()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var category = await AnnouncementCategoryApi.CreateAsync(client);

        var response = await client.PutAsJsonAsync(
            $"{AnnouncementCategoryApi.AdminUrl}/{category.Id}", new SaveCategoryRequest(category.Name));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Update_NameOfOtherCategory_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var first = await AnnouncementCategoryApi.CreateAsync(client);
        var second = await AnnouncementCategoryApi.CreateAsync(client);

        var response = await client.PutAsJsonAsync(
            $"{AnnouncementCategoryApi.AdminUrl}/{second.Id}", new SaveCategoryRequest(first.Name));

        Assert.Equal(["Name"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Update_NameWithoutLettersOrDigits_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var category = await AnnouncementCategoryApi.CreateAsync(client);

        var response = await client.PutAsJsonAsync(
            $"{AnnouncementCategoryApi.AdminUrl}/{category.Id}", new SaveCategoryRequest("!!"));

        Assert.Equal(["Name"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task UnknownId_Returns404()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var url = $"{AnnouncementCategoryApi.AdminUrl}/999999";

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.PutAsJsonAsync(url, new SaveCategoryRequest("Nešto"))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Delete_EmptyCategory_Returns204()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var category = await AnnouncementCategoryApi.CreateAsync(client);

        var response = await client.DeleteAsync($"{AnnouncementCategoryApi.AdminUrl}/{category.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.DoesNotContain(await AnnouncementCategoryApi.AdminListAsync(client), c => c.Id == category.Id);
    }

    [Fact]
    public async Task Delete_WithAnnouncements_Returns409AndKeepsCategory()
    {
        var client = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var category = await AnnouncementCategoryApi.CreateAsync(client);
        await AnnouncementCategoryApi.AddAnnouncementAsync(factory.Services, category.Id);

        var response = await client.DeleteAsync($"{AnnouncementCategoryApi.AdminUrl}/{category.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var kept = (await AnnouncementCategoryApi.AdminListAsync(client)).Single(c => c.Id == category.Id);
        Assert.Equal(1, kept.AnnouncementCount);
    }

    [Fact]
    public async Task AdminEndpoints_AsStudent_Return403()
    {
        var admin = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var category = await AnnouncementCategoryApi.CreateAsync(admin);
        var student = await TestUsers.LoggedInClientAsync(factory);
        var url = $"{AnnouncementCategoryApi.AdminUrl}/{category.Id}";

        var responses = new[]
        {
            await student.GetAsync(AnnouncementCategoryApi.AdminUrl),
            await student.GetAsync(url),
            await AnnouncementCategoryApi.PostAsync(student, AnnouncementCategoryApi.NewName()),
            await student.PutAsJsonAsync(url, new SaveCategoryRequest("Preimenovano")),
            await student.DeleteAsync(url),
        };

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.Equal(category.Name, (await AnnouncementCategoryApi.AdminListAsync(admin)).Single(c => c.Id == category.Id).Name);
    }

    [Fact]
    public async Task AdminEndpoints_AsEditor_ReadOnly()
    {
        var admin = await TestUsers.LoggedInClientAsync(factory, Roles.Admin);
        var category = await AnnouncementCategoryApi.CreateAsync(admin);
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var url = $"{AnnouncementCategoryApi.AdminUrl}/{category.Id}";

        Assert.Equal(HttpStatusCode.OK, (await editor.GetAsync(AnnouncementCategoryApi.AdminUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await editor.GetAsync(url)).StatusCode);
        var changes = new[]
        {
            await AnnouncementCategoryApi.PostAsync(editor, AnnouncementCategoryApi.NewName()),
            await editor.PutAsJsonAsync(url, new SaveCategoryRequest("Preimenovano")),
            await editor.DeleteAsync(url),
        };

        Assert.All(changes, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.Equal(category.Name, (await AnnouncementCategoryApi.AdminListAsync(admin)).Single(c => c.Id == category.Id).Name);
    }

    [Fact]
    public async Task Endpoints_WithoutLogin_Return401()
    {
        var client = factory.CreateApiClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(AnnouncementCategoryApi.Url)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(AnnouncementCategoryApi.AdminUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await AnnouncementCategoryApi.PostAsync(client, AnnouncementCategoryApi.NewName())).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.GetAsync($"{AnnouncementCategoryApi.AdminUrl}/1")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.PutAsJsonAsync($"{AnnouncementCategoryApi.AdminUrl}/1", new SaveCategoryRequest("Nešto"))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.DeleteAsync($"{AnnouncementCategoryApi.AdminUrl}/1")).StatusCode);
    }
}
