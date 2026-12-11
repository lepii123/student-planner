using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Pravila ocjena (PLAN 7.7, D47): položen, težinski prosjek i ostvareni ECTS.</summary>
public sealed class GradeRulesTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(3, true)]
    [InlineData(5, true)]
    public void IsPassed_OnlyTwoToFive(int? grade, bool expected)
    {
        Assert.Equal(expected, GradeRules.IsPassed(grade));
    }

    [Fact]
    public void WeightedAverage_ByEcts_TwoDecimals()
    {
        // (4·7 + 3·7 + 5·5) / 19 = 74 / 19 = 3,8947…
        Assert.Equal(3.89m, GradeRules.WeightedAverage([(4, 7), (3, 7), (5, 5)]));
    }

    [Fact]
    public void WeightedAverage_IgnoresFailedAndUngraded()
    {
        Assert.Equal(5.00m, GradeRules.WeightedAverage([(5, 6), (1, 6), (null, 4)]));
    }

    [Fact]
    public void WeightedAverage_MidpointRoundsUp()
    {
        // (4·7 + 5·1) / 8 = 4,125 → 4,13 (decimal: bez binarne greške)
        Assert.Equal(4.13m, GradeRules.WeightedAverage([(4, 7), (5, 1)]));
    }

    [Fact]
    public void WeightedAverage_NullWithoutPassedCourses()
    {
        Assert.Null(GradeRules.WeightedAverage([]));
        Assert.Null(GradeRules.WeightedAverage([(1, 6), (null, 5)]));
    }

    [Fact]
    public void EarnedEcts_OnlyPassed()
    {
        Assert.Equal(10, GradeRules.EarnedEcts([(4, 7), (1, 6), (null, 5), (2, 3)]));
    }
}
