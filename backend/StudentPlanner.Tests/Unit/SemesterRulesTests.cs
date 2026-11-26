using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Pravila semestra (PLAN 7.6, D29, D32) kao čiste funkcije.</summary>
public sealed class SemesterRulesTests
{
    private static readonly DateOnly Today = new(2026, 11, 26);

    [Theory]
    [InlineData("2026-10-05", "2027-01-24", 112)] // pon → ned, 16 tjedana
    [InlineData("2026-10-05", "2026-10-05", 1)]   // isti dan = 1 dan
    [InlineData("2026-12-30", "2027-01-02", 4)]   // preko nove godine
    [InlineData("2028-02-27", "2028-03-01", 4)]   // prijestupna godina (29. 2.)
    public void DurationInDays_CountsBothEnds(string start, string end, int expected)
    {
        Assert.Equal(expected, SemesterRules.DurationInDays(DateOnly.Parse(start), DateOnly.Parse(end)));
    }

    [Theory]
    [InlineData(83, false)]
    [InlineData(84, true)]   // 12 tjedana
    [InlineData(112, true)]  // 16 tjedana
    [InlineData(126, true)]  // 18 tjedana
    [InlineData(127, false)]
    [InlineData(21, false)]
    public void HasAllowedDuration_Between12And18Weeks(int days, bool expected)
    {
        var start = new DateOnly(2026, 10, 5);
        var end = start.AddDays(days - 1);

        Assert.Equal(expected, SemesterRules.HasAllowedDuration(start, end));
    }

    [Theory]
    [InlineData("2026-11-27", "2027-03-01", SemesterStatus.Upcoming)] // počinje sutra
    [InlineData("2026-11-26", "2027-03-01", SemesterStatus.Current)]  // počinje danas
    [InlineData("2026-08-01", "2026-11-26", SemesterStatus.Current)]  // završava danas — još traje
    [InlineData("2026-08-01", "2026-11-25", SemesterStatus.Ended)]    // završio jučer
    public void GetStatus_BoundariesAroundToday(string start, string end, SemesterStatus expected)
    {
        Assert.Equal(expected, SemesterRules.GetStatus(DateOnly.Parse(start), DateOnly.Parse(end), Today));
    }

    [Theory]
    [InlineData("2026-10-05", "2027-01-24", "2027-01-24", "2027-05-01", true)]  // isti dan na granici
    [InlineData("2026-10-05", "2027-01-24", "2027-01-25", "2027-05-01", false)] // dan poslije
    [InlineData("2026-10-05", "2027-01-24", "2026-11-01", "2026-12-01", true)]  // unutar
    [InlineData("2026-10-05", "2027-01-24", "2026-01-01", "2026-10-04", false)] // završava dan prije
    public void Overlap_SharedDayCounts(string startA, string endA, string startB, string endB, bool expected)
    {
        Assert.Equal(expected, SemesterRules.Overlap(
            DateOnly.Parse(startA), DateOnly.Parse(endA), DateOnly.Parse(startB), DateOnly.Parse(endB)));
    }

    [Fact]
    public void PickCurrent_PrefersOngoing_ThenNearestUpcoming_ThenLatestEnded()
    {
        var ended = Semester(1, "2025-10-06", "2026-01-25");
        var laterEnded = Semester(2, "2026-03-02", "2026-06-21");
        var ongoing = Semester(3, "2026-10-05", "2027-01-24");
        var upcoming = Semester(4, "2027-03-01", "2027-06-20");
        var farUpcoming = Semester(5, "2027-10-04", "2028-01-23");

        Assert.Equal(3, SemesterRules.PickCurrent([ended, ongoing, upcoming], Today)!.Id);
        Assert.Equal(4, SemesterRules.PickCurrent([ended, farUpcoming, upcoming], Today)!.Id);
        Assert.Equal(2, SemesterRules.PickCurrent([ended, laterEnded], Today)!.Id);
        Assert.Null(SemesterRules.PickCurrent([], Today));
    }

    private static Semester Semester(int id, string start, string end) =>
        new() { Id = id, StartDate = DateOnly.Parse(start), EndDate = DateOnly.Parse(end) };
}
