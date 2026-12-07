using StudentPlanner.Api.Extensions;

namespace StudentPlanner.Tests.Unit;

/// <summary>Vremena se spremaju na minutu (D37): MySQL TIME bi dijelove sekunde zaokružio.</summary>
public sealed class TimeOnlyExtensionsTests
{
    [Theory]
    [InlineData("10:15:42", "10:15")]
    [InlineData("23:59:59.9", "23:59")] // bez skraćivanja bi baza spremila 24:00:00
    [InlineData("08:00", "08:00")]
    public void TruncateToMinutes_DropsSecondsWithoutRounding(string time, string expected)
    {
        Assert.Equal(TimeOnly.Parse(expected), TimeOnly.Parse(time).TruncateToMinutes());
    }
}
