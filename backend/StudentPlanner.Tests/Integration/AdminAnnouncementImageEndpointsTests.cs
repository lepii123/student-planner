using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Dtos.Announcements;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Slika uz obavijest (PLAN 10.3, D53): samo JPEG/PNG/WebP do 2 MB po stvarnim bajtovima, novo
/// nasumično ime, spremanje izvan wwwroot, posluživanje na /uploads samo prijavljenima.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class AdminAnnouncementImageEndpointsTests(TestWebApplicationFactory factory)
{
    private string UploadsDirectory => factory.Services.GetRequiredService<AnnouncementImageStorage>().DirectoryPath;

    [Theory]
    [InlineData("jpeg", ".jpg")]
    [InlineData("png", ".png")]
    [InlineData("webp", ".webp")]
    public async Task Upload_AllowedType_SavedUnderRandomNameWithDetectedExtension(string type, string extension)
    {
        var (editor, announcement) = await DraftAsync();
        var header = type switch
        {
            "jpeg" => TestImages.JpegHeader,
            "png" => TestImages.PngHeader,
            _ => TestImages.WebPHeader,
        };

        // Ime i Content-Type klijenta su namjerno pogrešni: odlučuju samo bajtovi.
        var response = await TestImages.UploadAsync(
            editor, announcement.Id, TestImages.WithHeader(header, 500), "../../evil.txt", "text/plain");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = (await response.Content.ReadFromJsonAsync<AdminAnnouncementResponse>())!;
        var fileName = FileNameOf(updated.ImageUrl);
        Assert.Matches("^[0-9a-f]{32}" + extension.Replace(".", "\\.") + "$", fileName);
        Assert.Equal(500, new FileInfo(Path.Combine(UploadsDirectory, fileName)).Length);
        Assert.True(updated.UpdatedAtUtc > announcement.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("<svg xmlns=\"http://www.w3.org/2000/svg\"><script>alert(1)</script></svg>")]
    [InlineData("obični tekst preimenovan u .png")]
    [InlineData("GIF89a......")]
    public async Task Upload_NotAllowedContent_Returns400_AndSavesNothing(string content)
    {
        var (editor, announcement) = await DraftAsync();
        var before = Directory.GetFiles(UploadsDirectory).Length;

        var response = await TestImages.UploadAsync(
            editor, announcement.Id, System.Text.Encoding.UTF8.GetBytes(content), "slika.png", "image/png");

        var errors = await ProblemAssert.ValidationErrorsAsync(response);
        Assert.Equal(["Image"], errors.Keys);
        Assert.Equal(before, Directory.GetFiles(UploadsDirectory).Length);
    }

    [Fact]
    public async Task Upload_ExactlyMaxSize_Ok_OneByteMore_Returns400()
    {
        var (editor, announcement) = await DraftAsync();

        var max = await TestImages.UploadAsync(editor, announcement.Id, TestImages.Png((int)ImageFileRules.MaxBytes));
        var tooBig = await TestImages.UploadAsync(
            editor, announcement.Id, TestImages.Png((int)ImageFileRules.MaxBytes + 1));

        Assert.Equal(HttpStatusCode.OK, max.StatusCode);
        Assert.Equal(["Image"], (await ProblemAssert.ValidationErrorsAsync(tooBig)).Keys);
    }

    [Fact]
    public async Task Upload_FarOverRequestLimit_Returns400_AndSavesNothing()
    {
        var (editor, announcement) = await DraftAsync();
        var before = Directory.GetFiles(UploadsDirectory).Length;

        // Forma se prestane čitati na granici (RequestFormLimits), pa servis datoteku ni ne vidi.
        var response = await TestImages.UploadAsync(editor, announcement.Id, TestImages.Png(3 * 1024 * 1024));

        Assert.NotEmpty(await ProblemAssert.ValidationErrorsAsync(response));
        Assert.Equal(before, Directory.GetFiles(UploadsDirectory).Length);
    }

    [Fact]
    public async Task Upload_EmptyFileOrMissingField_Returns400()
    {
        var (editor, announcement) = await DraftAsync();

        var empty = await TestImages.UploadAsync(editor, announcement.Id, []);
        var missing = await editor.PostAsync(
            TestImages.ImageUrl(announcement.Id), new MultipartFormDataContent { { new StringContent("x"), "Other" } });

        Assert.Equal(["Image"], (await ProblemAssert.ValidationErrorsAsync(empty)).Keys);
        Assert.Equal(["Image"], (await ProblemAssert.ValidationErrorsAsync(missing)).Keys);
    }

    [Fact]
    public async Task Upload_NotMultipart_Returns415()
    {
        var (editor, announcement) = await DraftAsync();

        var response = await editor.PostAsJsonAsync(TestImages.ImageUrl(announcement.Id), new { Image = "x" });

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Upload_NonexistentAnnouncement_Returns404()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);

        var response = await TestImages.UploadAsync(editor, 999_999, TestImages.Png());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Upload_Student_Returns403()
    {
        var (_, announcement) = await DraftAsync();
        var student = await TestUsers.LoggedInClientAsync(factory);

        var response = await TestImages.UploadAsync(student, announcement.Id, TestImages.Png());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Upload_Replace_DeletesOldFile()
    {
        var (editor, announcement) = await DraftAsync();
        var first = FileNameOf((await TestImages.UploadOkAsync(editor, announcement.Id)).ImageUrl);

        var second = FileNameOf((await TestImages.UploadOkAsync(editor, announcement.Id)).ImageUrl);

        Assert.NotEqual(first, second);
        Assert.False(File.Exists(Path.Combine(UploadsDirectory, first)));
        Assert.True(File.Exists(Path.Combine(UploadsDirectory, second)));
    }

    [Fact]
    public async Task DeleteImage_RemovesFileAndUrl_AndIsIdempotent()
    {
        var (editor, announcement) = await DraftAsync();
        var fileName = FileNameOf((await TestImages.UploadOkAsync(editor, announcement.Id)).ImageUrl);

        var first = await editor.DeleteAsync(TestImages.ImageUrl(announcement.Id));
        var again = await editor.DeleteAsync(TestImages.ImageUrl(announcement.Id));

        Assert.Equal((HttpStatusCode.NoContent, HttpStatusCode.NoContent), (first.StatusCode, again.StatusCode));
        Assert.False(File.Exists(Path.Combine(UploadsDirectory, fileName)));
        var reloaded = await editor.GetFromJsonAsync<AdminAnnouncementResponse>(AnnouncementApi.AdminItemUrl(announcement.Id));
        Assert.Null(reloaded!.ImageUrl);
    }

    [Fact]
    public async Task DeleteImage_NonexistentAnnouncement_Returns404()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);

        var response = await editor.DeleteAsync(TestImages.ImageUrl(999_999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAnnouncement_DeletesImageFile()
    {
        var (editor, announcement) = await DraftAsync();
        var fileName = FileNameOf((await TestImages.UploadOkAsync(editor, announcement.Id)).ImageUrl);

        var response = await editor.DeleteAsync(AnnouncementApi.AdminItemUrl(announcement.Id));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(File.Exists(Path.Combine(UploadsDirectory, fileName)));
    }

    [Fact]
    public async Task ServedImage_LoggedIn_WithTypeAndNosniff_ReadingDetailHasUrl()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.AddAsync(factory.Services);
        var published = await AnnouncementApi.CreatePublishedAsync(editor, category.Id, "Sa slikom " + Guid.NewGuid().ToString("N")[..6]);
        var imageUrl = (await TestImages.UploadOkAsync(editor, published.Id)).ImageUrl!;
        var student = await TestUsers.LoggedInClientAsync(factory);

        var detail = await student.GetFromJsonAsync<AnnouncementResponse>($"{AnnouncementApi.Url}/{published.Slug}");
        var image = await student.GetAsync(imageUrl);

        Assert.Equal(imageUrl, detail!.ImageUrl);
        Assert.Equal(HttpStatusCode.OK, image.StatusCode);
        Assert.Equal("image/png", image.Content.Headers.ContentType?.MediaType);
        Assert.Equal("nosniff", image.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal(TestImages.Png(), await image.Content.ReadAsByteArrayAsync());
    }

    [Fact]
    public async Task ServedImage_Anonymous_Returns401()
    {
        var (editor, announcement) = await DraftAsync();
        var imageUrl = (await TestImages.UploadOkAsync(editor, announcement.Id)).ImageUrl!;

        var response = await factory.CreateApiClient().GetAsync(imageUrl);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ServedImage_Missing_Returns404()
    {
        var student = await TestUsers.LoggedInClientAsync(factory);

        var response = await student.GetAsync($"{AnnouncementImageStorage.UrlPath}/{Guid.NewGuid():N}.png");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<(HttpClient Editor, AdminAnnouncementResponse Announcement)> DraftAsync()
    {
        var editor = await TestUsers.LoggedInClientAsync(factory, Roles.Editor);
        var category = await AnnouncementCategoryApi.AddAsync(factory.Services);
        return (editor, await AnnouncementApi.CreateAsync(editor, category.Id));
    }

    private static string FileNameOf(string? imageUrl)
    {
        Assert.NotNull(imageUrl);
        Assert.StartsWith(AnnouncementImageStorage.UrlPath + "/", imageUrl);
        return imageUrl[(AnnouncementImageStorage.UrlPath.Length + 1)..];
    }
}
