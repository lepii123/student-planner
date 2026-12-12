using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Slug iz naziva (D48): mala slova, bez dijakritika, crtice; jedinstvenost nastavkom -2, -3…</summary>
public sealed class SlugRulesTests
{
    [Theory]
    [InlineData("Savjeti za učenje", "savjeti-za-ucenje")]
    [InlineData("Čćšž ČĆŠŽ", "ccsz-ccsz")]
    [InlineData("Đak i đon", "djak-i-djon")]
    [InlineData("Rokovi i upisi 2026./2027.", "rokovi-i-upisi-2026-2027")]
    [InlineData("  --Kolokvij!!  (1)--  ", "kolokvij-1")]
    [InlineData("Café über", "cafe-uber")]
    public void Slugify_LowercaseAsciiWithDashes(string text, string expected)
    {
        Assert.Equal(expected, SlugRules.Slugify(text, 60));
    }

    [Theory]
    [InlineData("!!")]
    [InlineData("  ")]
    [InlineData("")]
    public void Slugify_NoLettersOrDigits_Empty(string text)
    {
        Assert.Equal("", SlugRules.Slugify(text, 60));
    }

    [Fact]
    public void Slugify_TruncatesWithoutTrailingDash()
    {
        // "rokovi-i-upisi" skraćeno na 7 znakova je "rokovi-" → crtica se briše.
        Assert.Equal("rokovi", SlugRules.Slugify("Rokovi i upisi", 7));
    }

    [Fact]
    public void MakeUnique_FreeBase_Unchanged()
    {
        Assert.Equal("savjeti", SlugRules.MakeUnique("savjeti", ["obavijesti", "savjeti-2"], 60));
    }

    [Fact]
    public void MakeUnique_TakenBase_FirstFreeNumber()
    {
        Assert.Equal("savjeti-3", SlugRules.MakeUnique("savjeti", ["savjeti", "savjeti-2"], 60));
    }

    [Fact]
    public void MakeUnique_IgnoresCase()
    {
        Assert.Equal("savjeti-2", SlugRules.MakeUnique("savjeti", ["SAVJETI"], 60));
    }

    [Fact]
    public void MakeUnique_TruncatesBaseNotSuffix()
    {
        // Najviše 8 znakova: "-2" mora stati, pa osnova "abcdefgh" postaje "abcdef".
        Assert.Equal("abcdef-2", SlugRules.MakeUnique("abcdefgh", ["abcdefgh"], 8));
    }
}
