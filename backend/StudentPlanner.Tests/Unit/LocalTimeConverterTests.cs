using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Lokalno vrijeme → UTC u zoni Europe/Zagreb (PLAN 7.5): 10:00 ostaje 10:00 i nakon promjene vremena.</summary>
public sealed class LocalTimeConverterTests
{
    private static readonly TimeZoneInfo Zagreb = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zagreb");

    private static DateTime Convert(string date, string time) =>
        LocalTimeConverter.ToUtc(DateOnly.Parse(date), TimeOnly.Parse(time), Zagreb);

    private static DateTime Utc(string value) => DateTime.SpecifyKind(DateTime.Parse(value), DateTimeKind.Utc);

    [Theory]
    [InlineData("2026-03-28", "2026-03-28T09:00:00")]   // subota prije prelaska na ljetno (+01:00)
    [InlineData("2026-03-30", "2026-03-30T08:00:00")]   // ponedjeljak poslije (+02:00)
    [InlineData("2026-10-24", "2026-10-24T08:00:00")]   // subota prije prelaska na zimsko (+02:00)
    [InlineData("2026-10-26", "2026-10-26T09:00:00")]   // ponedjeljak poslije (+01:00)
    public void TenOClock_StaysTenOClockLocally(string date, string expectedUtc)
    {
        var utc = Convert(date, "10:00");

        Assert.Equal(Utc(expectedUtc), utc);
        Assert.Equal(DateTimeKind.Utc, utc.Kind);
        Assert.Equal(new TimeOnly(10, 0), TimeOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utc, Zagreb)));
    }

    [Fact]
    public void SkippedHour_MovesOneHourForward()
    {
        // 29. 3. 2026. sat skače s 02:00 na 03:00, pa 02:30 ne postoji → 03:30 ljetno = 01:30 UTC.
        Assert.Equal(Utc("2026-03-29T01:30:00"), Convert("2026-03-29", "02:30"));
    }

    [Fact]
    public void RepeatedHour_TakesFirstOccurrence()
    {
        // 25. 10. 2026. 02:30 se dogodi dvaput; prvi put je još ljetno vrijeme (+02:00).
        Assert.Equal(Utc("2026-10-25T00:30:00"), Convert("2026-10-25", "02:30"));
    }

    [Fact]
    public void Midnight_IsPreviousDayInUtc()
    {
        Assert.Equal(Utc("2026-11-30T23:00:00"), Convert("2026-12-01", "00:00"));
    }
}
