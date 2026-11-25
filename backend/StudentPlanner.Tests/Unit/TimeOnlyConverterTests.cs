using StudentPlanner.Api.Data.Converters;

namespace StudentPlanner.Tests.Unit;

/// <summary>TimeOnly ↔ TimeSpan pretvorba za MySQL TIME stupac (odluka D20).</summary>
public sealed class TimeOnlyConverterTests
{
    private readonly TimeOnlyConverter converter = new();

    [Fact]
    public void ToProvider_ReturnsTimeSinceMidnight()
    {
        var result = (TimeSpan)converter.ConvertToProvider(new TimeOnly(8, 15))!;

        Assert.Equal(new TimeSpan(8, 15, 0), result);
    }

    [Fact]
    public void FromProvider_ReturnsTimeOfDay()
    {
        var result = (TimeOnly)converter.ConvertFromProvider(new TimeSpan(14, 30, 0))!;

        Assert.Equal(new TimeOnly(14, 30), result);
    }

    [Theory]
    [InlineData(0, 0, 0)]    // ponoć
    [InlineData(12, 30, 0)]
    [InlineData(23, 59, 0)]  // rok "do 23:59"
    [InlineData(23, 59, 59)]
    public void RoundTrip_ReturnsOriginalTime(int hour, int minute, int second)
    {
        var original = new TimeOnly(hour, minute, second);

        var stored = converter.ConvertToProvider(original);
        var result = (TimeOnly)converter.ConvertFromProvider(stored)!;

        Assert.Equal(original, result);
    }
}
