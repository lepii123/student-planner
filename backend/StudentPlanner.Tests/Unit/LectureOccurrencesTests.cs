using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Generiranje termina rasporeda (PLAN 7.5): parni/neparni tjedan semestra, rubovi semestra i raspona.</summary>
public sealed class LectureOccurrencesTests
{
    // Ponedjeljak 5. 10. 2026. — semestar od 16 tjedana do nedjelje 24. 1. 2027.
    private static readonly DateOnly MondayStart = new(2026, 10, 5);
    private static readonly DateOnly SemesterEnd = new(2027, 1, 24);

    private static DateOnly D(string value) => DateOnly.Parse(value);

    private static List<DateOnly> Dates(
        Weekday day, ScheduleRecurrence recurrence, string from, string to,
        DateOnly? semesterStart = null, DateOnly? semesterEnd = null) =>
        LectureOccurrences.Dates(
            day, recurrence, semesterStart ?? MondayStart, semesterEnd ?? SemesterEnd, D(from), D(to)).ToList();

    [Fact]
    public void Weekly_EveryWeekInRange()
    {
        Assert.Equal([D("2026-10-05"), D("2026-10-12"), D("2026-10-19"), D("2026-10-26")],
            Dates(Weekday.Monday, ScheduleRecurrence.Weekly, "2026-10-01", "2026-11-01"));
    }

    [Fact]
    public void OddWeeks_FirstThirdFifth()
    {
        Assert.Equal([D("2026-10-07"), D("2026-10-21"), D("2026-11-04")],
            Dates(Weekday.Wednesday, ScheduleRecurrence.OddWeeks, "2026-10-01", "2026-11-09"));
    }

    [Fact]
    public void EvenWeeks_SecondFourthSixth()
    {
        Assert.Equal([D("2026-10-14"), D("2026-10-28"), D("2026-11-11")],
            Dates(Weekday.Wednesday, ScheduleRecurrence.EvenWeeks, "2026-10-01", "2026-11-16"));
    }

    [Fact]
    public void SemesterStartingMidWeek_FirstWeekIsTheWeekOfStart()
    {
        // Početak u srijedu 7. 10.: 1. tjedan je 5.–11. 10., pa ponedjeljak 5. 10. nije u nastavi,
        // a ponedjeljak 12. 10. je već 2. (parni) tjedan.
        var start = new DateOnly(2026, 10, 7);

        Assert.Equal([D("2026-10-19"), D("2026-11-02")],
            Dates(Weekday.Monday, ScheduleRecurrence.OddWeeks, "2026-10-01", "2026-11-09", semesterStart: start));
        Assert.Equal([D("2026-10-12"), D("2026-10-26")],
            Dates(Weekday.Monday, ScheduleRecurrence.EvenWeeks, "2026-10-01", "2026-11-09", semesterStart: start));
        Assert.Equal([D("2026-10-07")],
            Dates(Weekday.Wednesday, ScheduleRecurrence.OddWeeks, "2026-10-01", "2026-10-12", semesterStart: start));
    }

    [Fact]
    public void RangeEnd_IsExclusive()
    {
        Assert.Equal([D("2026-10-12")],
            Dates(Weekday.Monday, ScheduleRecurrence.Weekly, "2026-10-12", "2026-10-19"));
    }

    [Fact]
    public void SemesterEnd_IsInclusive_AndNothingAfterIt()
    {
        // Zadnji dan nastave je nedjelja 24. 1. 2027.
        Assert.Equal([D("2027-01-24")],
            Dates(Weekday.Sunday, ScheduleRecurrence.Weekly, "2027-01-20", "2027-02-15"));
        Assert.Equal([D("2027-01-18")],
            Dates(Weekday.Monday, ScheduleRecurrence.Weekly, "2027-01-18", "2027-02-15"));
    }

    [Fact]
    public void RangeOutsideSemester_IsEmpty()
    {
        Assert.Empty(Dates(Weekday.Monday, ScheduleRecurrence.Weekly, "2027-02-01", "2027-03-01"));
        Assert.Empty(Dates(Weekday.Monday, ScheduleRecurrence.Weekly, "2026-09-01", "2026-10-05"));
    }

    [Theory]
    [InlineData("2026-10-05", 1)]
    [InlineData("2026-10-11", 1)]   // nedjelja je još 1. tjedan
    [InlineData("2026-10-12", 2)]
    [InlineData("2027-01-24", 16)]
    public void WeekOfSemester_CountsFromMondayOfFirstWeek(string date, int expected)
    {
        Assert.Equal(expected, LectureOccurrences.WeekOfSemester(MondayStart, D(date)));
    }

    [Theory]
    [InlineData("2026-10-05", "2026-10-05")]
    [InlineData("2026-10-07", "2026-10-05")]
    [InlineData("2026-10-11", "2026-10-05")]   // nedjelja pripada tjednu od ponedjeljka prije nje
    public void MondayOf_WeekStartsOnMonday(string date, string monday)
    {
        Assert.Equal(D(monday), LectureOccurrences.MondayOf(D(date)));
    }
}
