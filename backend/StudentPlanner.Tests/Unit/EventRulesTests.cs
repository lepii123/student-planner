using System.Text.Json;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Vrijeme vlastitog događaja (PLAN 8.1, D42): oznaka zone, UTC na minutu, raspon i trajanje.</summary>
public sealed class EventRulesTests
{
    private static DateTime Utc(string value) => DateTime.SpecifyKind(DateTime.Parse(value), DateTimeKind.Utc);

    /// <summary>Vrijeme s pomakom (Kind = Local, u zoni računala), kao kad ga pročita System.Text.Json.</summary>
    private static DateTime WithOffset(string value) => DateTimeOffset.Parse(value).LocalDateTime;

    /// <summary>Kroz pravi deserializer, kako DTO dobiva vrijednost iz tijela zahtjeva.</summary>
    private static DateTime FromJson(string value) => JsonSerializer.Deserialize<DateTime>($"\"{value}\"");

    [Fact]
    public void ToUtcMinute_Utc_DropsSecondsAndFractions()
    {
        var result = EventRules.ToUtcMinute(Utc("2026-12-10T17:05:59.999"));

        Assert.Equal(Utc("2026-12-10T17:05:00"), result);
        Assert.Equal(DateTimeKind.Utc, result!.Value.Kind);
    }

    [Theory]
    [InlineData("2026-12-10T18:00:00+01:00", "2026-12-10T17:00:00")]   // zimsko vrijeme
    [InlineData("2026-07-10T18:00:00+02:00", "2026-07-10T16:00:00")]   // ljetno vrijeme
    [InlineData("2026-10-25T02:30:00+02:00", "2026-10-25T00:30:00")]   // dvaput 02:30 (kraj ljetnog), prvi put
    [InlineData("2026-10-25T02:30:00+01:00", "2026-10-25T01:30:00")]   // … i drugi put
    public void ToUtcMinute_WithOffset_ConvertsToUtc(string input, string expectedUtc)
    {
        Assert.Equal(Utc(expectedUtc), EventRules.ToUtcMinute(WithOffset(input)));
    }

    [Theory]
    [InlineData("2026-12-10T18:00:30+01:00", "2026-12-10T17:00:00")]
    [InlineData("2026-12-10T17:00:30Z", "2026-12-10T17:00:00")]
    [InlineData("2026-10-25T02:30:00+02:00", "2026-10-25T00:30:00")]   // dvostruki sat; u zoni Zagreba
    [InlineData("2026-10-25T02:30:00+01:00", "2026-10-25T01:30:00")]   // računala stvarno dvoznačan
    public void ToUtcMinute_FromJson_ConvertsToUtc(string json, string expectedUtc)
    {
        Assert.Equal(Utc(expectedUtc), EventRules.ToUtcMinute(FromJson(json)));
    }

    [Fact]
    public void ToUtcMinute_FromJsonWithoutZone_IsNull()
    {
        Assert.Null(EventRules.ToUtcMinute(FromJson("2026-12-10T17:00:00")));
    }

    [Fact]
    public void ToUtcMinute_WithoutZone_IsNull()
    {
        Assert.Null(EventRules.ToUtcMinute(new DateTime(2026, 12, 10, 17, 0, 0, DateTimeKind.Unspecified)));
    }

    [Fact]
    public void Validate_NormalEvent_HasNoErrors()
    {
        Assert.Empty(EventRules.Validate(Utc("2026-12-10T17:00:00"), Utc("2026-12-10T18:30:00")));
    }

    [Fact]
    public void Validate_OverMidnight_IsAllowed()
    {
        Assert.Empty(EventRules.Validate(Utc("2026-12-10T22:00:00"), Utc("2026-12-11T01:00:00")));
    }

    [Fact]
    public void Validate_WithoutZone_ErrorOnEachField()
    {
        var unspecified = new DateTime(2026, 12, 10, 17, 0, 0, DateTimeKind.Unspecified);

        var errors = EventRules.Validate(unspecified, unspecified.AddHours(1));

        Assert.Equal(["EndAtUtc", "StartAtUtc"], errors.Keys.Order());
    }

    [Theory]
    [InlineData("2026-12-10T18:00:00", "2026-12-10T18:00:00")]   // isti trenutak
    [InlineData("2026-12-10T18:00:00", "2026-12-10T17:00:00")]   // kraj prije početka
    [InlineData("2026-12-10T18:00:10", "2026-12-10T18:00:50")]   // jednaki nakon odbacivanja sekundi
    public void Validate_EndNotAfterStart_ErrorOnEnd(string start, string end)
    {
        Assert.Equal(["EndAtUtc"], EventRules.Validate(Utc(start), Utc(end)).Keys);
    }

    [Fact]
    public void Validate_ExactlyFourteenDays_IsAllowed()
    {
        var start = Utc("2026-12-10T08:00:00");

        Assert.Empty(EventRules.Validate(start, start + EventRules.MaxDuration));
    }

    [Fact]
    public void Validate_LongerThanFourteenDays_ErrorOnEnd()
    {
        var start = Utc("2026-12-10T08:00:00");

        var errors = EventRules.Validate(start, start + EventRules.MaxDuration + TimeSpan.FromMinutes(1));

        Assert.Equal(["EndAtUtc"], errors.Keys);
    }

    [Theory]
    [InlineData("1999-12-31T23:59:00", "2000-01-01T01:00:00", "StartAtUtc")]
    [InlineData("2100-12-31T23:00:00", "2101-01-01T01:00:00", "EndAtUtc")]
    public void Validate_YearOutOfRange_ErrorOnThatField(string start, string end, string field)
    {
        Assert.Equal([field], EventRules.Validate(Utc(start), Utc(end)).Keys);
    }
}
