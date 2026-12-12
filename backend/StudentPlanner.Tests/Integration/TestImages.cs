using System.Net.Http.Headers;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Announcements;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Male "slike" za testove uploada: dovoljni su ispravni prvi bajtovi (server sliku ne otvara).
/// Ostatak je popuna do tražene veličine.
/// </summary>
public static class TestImages
{
    public static readonly byte[] JpegHeader = [0xFF, 0xD8, 0xFF, 0xE0];
    public static readonly byte[] PngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    public static readonly byte[] WebPHeader = "RIFF\x24\0\0\0WEBPVP8 "u8.ToArray();

    public static byte[] Png(int size = 100) => WithHeader(PngHeader, size);

    public static byte[] WithHeader(byte[] header, int size)
    {
        var bytes = new byte[size];
        header.CopyTo(bytes, 0);
        return bytes;
    }

    public static string ImageUrl(int announcementId) => $"{AnnouncementApi.AdminItemUrl(announcementId)}/image";

    /// <summary>Upload kao iz preglednika: multipart, polje "Image", ime i Content-Type koje bira klijent.</summary>
    public static Task<HttpResponseMessage> UploadAsync(
        HttpClient client, int announcementId, byte[] bytes, string fileName = "slika.png",
        string contentType = "image/png")
    {
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        var form = new MultipartFormDataContent { { file, "Image", fileName } };
        return client.PostAsync(ImageUrl(announcementId), form);
    }

    public static async Task<AdminAnnouncementResponse> UploadOkAsync(
        HttpClient client, int announcementId, byte[]? bytes = null)
    {
        var response = await UploadAsync(client, announcementId, bytes ?? Png());
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AdminAnnouncementResponse>())!;
    }
}
