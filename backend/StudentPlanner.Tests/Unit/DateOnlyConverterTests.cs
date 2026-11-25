using StudentPlanner.Api.Data.Converters;

namespace StudentPlanner.Tests.Unit;

/// <summary>DateOnly ↔ DateTime pretvorba za MySQL DATE stupac (odluka D20).</summary>
public sealed class DateOnlyConverterTests
{
    private readonly DateOnlyConverter converter = new();

    [Fact]
    public void ToProvider_ReturnsSameDateAtMidnight()
    {
        var result = (DateTime)converter.ConvertToProvider(new DateOnly(2026, 11, 25))!;

        Assert.Equal(new DateTime(2026, 11, 25, 0, 0, 0), result);
    }

    [Fact]
    public void FromProvider_IgnoresTimeOfDay()
    {
        // Rok "danas u 23:59" i dalje pripada danas, ne sutra.
        var result = (DateOnly)converter.ConvertFromProvider(new DateTime(2026, 11, 25, 23, 59, 59))!;

        Assert.Equal(new DateOnly(2026, 11, 25), result);
    }

    [Theory]
    [InlineData(2026, 11, 25)]
    [InlineData(2024, 2, 29)]  // prijestupna godina
    [InlineData(1, 1, 1)]      // DateOnly.MinValue
    [InlineData(9999, 12, 31)] // DateOnly.MaxValue
    public void RoundTrip_ReturnsOriginalDate(int year, int month, int day)
    {
        var original = new DateOnly(year, month, day);

        var stored = converter.ConvertToProvider(original);
        var result = (DateOnly)converter.ConvertFromProvider(stored)!;

        Assert.Equal(original, result);
    }
}
