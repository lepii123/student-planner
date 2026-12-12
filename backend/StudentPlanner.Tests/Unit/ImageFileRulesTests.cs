using System.Text;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Prepoznavanje slike po prvim bajtovima (PLAN 10.3, D53): samo JPEG, PNG i WebP.</summary>
public sealed class ImageFileRulesTests
{
    [Fact]
    public void Jpeg() => Assert.Equal(".jpg", Detect(0xFF, 0xD8, 0xFF, 0xE0, 0, 0x10));

    [Fact]
    public void Png() => Assert.Equal(".png", Detect(0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0));

    [Fact]
    public void WebP() => Assert.Equal(".webp", ImageFileRules.DetectExtension("RIFF\x24\0\0\0WEBPVP8 "u8));

    [Theory]
    [InlineData("<svg xmlns=\"http://www.w3.org/2000/svg\"><script>alert(1)</script></svg>")] // SVG: tekst
    [InlineData("<html><body>nije slika</body></html>")]
    [InlineData("GIF89a......")]          // GIF nije dopušten
    [InlineData("RIFF\0\0\0\0WAVEfmt ")]  // RIFF, ali zvuk, ne WebP
    [InlineData("%PDF-1.7")]
    [InlineData("")]
    public void OtherContent_IsRejected(string text)
    {
        Assert.Null(ImageFileRules.DetectExtension(Encoding.Latin1.GetBytes(text)));
    }

    [Fact]
    public void TooShort_IsRejected()
    {
        Assert.Null(Detect(0xFF, 0xD8));            // pola JPEG zaglavlja
        Assert.Null(Detect(0x89, 0x50, 0x4E, 0x47)); // pola PNG zaglavlja
        Assert.Null(ImageFileRules.DetectExtension("RIFF\0\0\0\0WEB"u8));
    }

    private static string? Detect(params byte[] header) => ImageFileRules.DetectExtension(header);
}
