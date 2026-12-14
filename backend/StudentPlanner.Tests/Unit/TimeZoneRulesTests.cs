using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Vremenska zona profila (D61): samo IANA id koji postoji.</summary>
public sealed class TimeZoneRulesTests
{
    [Theory]
    [InlineData("Europe/Zagreb")]
    [InlineData("Europe/London")]
    [InlineData("America/New_York")]
    [InlineData("Asia/Tokyo")]
    [InlineData("UTC")]
    public void IsValid_IanaZone_True(string id) => Assert.True(TimeZoneRules.IsValid(id));

    [Theory]
    [InlineData("Central Europe Standard Time")] // Windows id: .NET ga na Windowsu nađe, ali nije IANA
    [InlineData("Mars/Olympus_Mons")]
    [InlineData("Europe/Zagreb ")]
    [InlineData("europe/zagreb")]
    [InlineData("")]
    [InlineData("   ")]
    public void IsValid_NotIanaZone_False(string id) => Assert.False(TimeZoneRules.IsValid(id));

    [Fact]
    public void IsValid_TooLong_False() =>
        Assert.False(TimeZoneRules.IsValid("Europe/" + new string('a', TimeZoneRules.MaxIdLength)));
}
