using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Integrations.GoogleCalendar;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Google događaj → stavka kalendara (PLAN 9.2, 11.2, D58).</summary>
public sealed class GoogleCalendarItemsTests
{
    private static readonly TimeZoneInfo Zagreb = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zagreb");
    private static readonly DateOnly From = new(2026, 10, 19);
    private static readonly DateOnly To = new(2026, 10, 26);

    private static DateTime Utc(string value) => DateTime.SpecifyKind(DateTime.Parse(value), DateTimeKind.Utc);

    private static GoogleEvent Timed(string start, string end, string? title = "Sastanak") =>
        new("t", title, Utc(start), Utc(end), null, null, null, "https://g/t", false);

    private static GoogleEvent AllDay(DateOnly start, DateOnly? end) =>
        new("a", "Put", null, null, start, end, null, null, false);

    [Fact]
    public void Timed_IsReadOnlyGoogleItemWithUtcTimesAndLink()
    {
        var entry = GoogleCalendarItems.ToEntry(Timed("2026-10-20T07:00:00", "2026-10-20T08:00:00"), From, To, Zagreb)!;

        var item = entry.Item;
        Assert.Equal(("google:t", CalendarSource.Google, "Sastanak"), (item.Id, item.Source, item.Title));
        Assert.Equal(("2026-10-20T07:00:00Z", "2026-10-20T08:00:00Z", false), (item.Start, item.End, item.AllDay));
        Assert.Equal((false, "https://g/t"), (item.Editable, item.HtmlLink));
        Assert.Equal(Utc("2026-10-20T07:00:00"), entry.StartUtc);
    }

    [Fact]
    public void Timed_LocalDayIsInUserZone()
    {
        // 23:30 UTC 19. 10. je 01:30 20. 10. u Zagrebu (+02:00).
        var entry = GoogleCalendarItems.ToEntry(Timed("2026-10-19T23:30:00", "2026-10-20T00:30:00"), From, To, Zagreb)!;

        Assert.Equal(new DateOnly(2026, 10, 20), entry.LocalDay);
    }

    [Fact]
    public void Timed_EndBeforeStart_EndsAtStart()
    {
        var entry = GoogleCalendarItems.ToEntry(Timed("2026-10-20T07:00:00", "2026-10-20T06:00:00"), From, To, Zagreb)!;

        Assert.Equal(entry.Item.Start, entry.Item.End);
    }

    [Fact]
    public void AllDay_EndIsDayAfterLastDay()
    {
        var entry = GoogleCalendarItems.ToEntry(AllDay(new(2026, 10, 21), new(2026, 10, 23)), From, To, Zagreb)!;

        Assert.Equal(("2026-10-21", "2026-10-23", true), (entry.Item.Start, entry.Item.End, entry.Item.AllDay));
        Assert.Equal((new DateOnly(2026, 10, 21), (DateTime?)null), (entry.LocalDay, entry.StartUtc));
    }

    [Fact]
    public void AllDay_WithoutEnd_LastsOneDay()
    {
        var entry = GoogleCalendarItems.ToEntry(AllDay(new(2026, 10, 21), null), From, To, Zagreb)!;

        Assert.Equal("2026-10-22", entry.Item.End);
    }

    [Fact]
    public void AllDay_StartedBeforeRange_IsShown()
    {
        var entry = GoogleCalendarItems.ToEntry(AllDay(new(2026, 10, 17), new(2026, 10, 20)), From, To, Zagreb);

        Assert.NotNull(entry); // traje i 19. 10.
    }

    [Theory]
    [InlineData(2026, 10, 18, 2026, 10, 19)] // završio prije prvog dana (kraj nije uključen)
    [InlineData(2026, 10, 26, 2026, 10, 27)] // počinje na "to", koji nije uključen
    public void AllDay_OutsideRange_IsHidden(int sy, int sm, int sd, int ey, int em, int ed)
    {
        var entry = GoogleCalendarItems.ToEntry(AllDay(new(sy, sm, sd), new(ey, em, ed)), From, To, Zagreb);

        Assert.Null(entry);
    }

    [Theory]
    [InlineData(null, "")]                 // "(bez naslova)" dodaje frontend (D19)
    [InlineData("  Trening  ", "Trening")]
    public void Title_IsTrimmedOrEmpty(string? title, string expected)
    {
        var entry = GoogleCalendarItems.ToEntry(Timed("2026-10-20T07:00:00", "2026-10-20T08:00:00", title), From, To, Zagreb)!;

        Assert.Equal(expected, entry.Item.Title);
    }

    [Fact]
    public void WithoutStart_IsHidden()
    {
        var entry = GoogleCalendarItems.ToEntry(new GoogleEvent("x", "?", null, null, null, null, null, null, false), From, To, Zagreb);

        Assert.Null(entry);
    }

    [Fact]
    public void ToEntries_SkipsDeclinedInvitations()
    {
        var accepted = Timed("2026-10-20T07:00:00", "2026-10-20T08:00:00");
        var declined = accepted with { Id = "odbijeno", Declined = true };

        var entries = GoogleCalendarItems.ToEntries([accepted, declined], From, To, Zagreb);

        Assert.Equal(["google:t"], entries.Select(e => e.Item.Id));
    }
}
