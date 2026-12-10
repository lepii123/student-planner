using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Stavke kalendara (D43): poredak po lokalnom danu i termin u preskočenom satu.</summary>
public sealed class CalendarItemsTests
{
    private static readonly TimeZoneInfo Zagreb = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zagreb");

    private static CalendarItems.LectureRow Lecture(string start, string end) => new(
        new CourseScheduleSlot
        {
            Id = 7, DayOfWeek = Weekday.Sunday, StartTime = TimeOnly.Parse(start), EndTime = TimeOnly.Parse(end),
            Kind = ScheduleKind.Lab, Recurrence = ScheduleRecurrence.Weekly,
        },
        CourseId: 3, CourseName: "Baze podataka", CourseColor: "#6C5DD3",
        SemesterStart: new DateOnly(2027, 2, 15), SemesterEnd: new DateOnly(2027, 6, 6));

    [Fact]
    public void Lecture_InSkippedHour_EndIsNotBeforeStart()
    {
        // 28. 3. 2027. sat skače 02:00 → 03:00: početak 02:15 postaje 03:15, a kraj 03:00 bi bio prije.
        var item = CalendarItems.FromLecture(Lecture("02:15", "03:00"), new DateOnly(2027, 3, 28), Zagreb).Item;

        Assert.Equal("2027-03-28T01:15:00Z", item.Start);
        Assert.Equal(item.Start, item.End);
    }

    [Fact]
    public void Lecture_NormalDay_UsesLocalTimes()
    {
        var item = CalendarItems.FromLecture(Lecture("10:15", "12:00"), new DateOnly(2027, 3, 21), Zagreb).Item;

        Assert.Equal(("slot:7:2027-03-21", "2027-03-21T09:15:00Z", "2027-03-21T11:00:00Z"), (item.Id, item.Start, item.End));
    }

    [Fact]
    public void InOrder_LocalDayThenAllDayThenUtcStart()
    {
        var day = new DateOnly(2026, 10, 22);
        var entries = new[]
        {
            Entry("c", day, new DateTime(2026, 10, 21, 22, 30, 0, DateTimeKind.Utc)),   // 00:30 lokalno
            Entry("d", day.AddDays(1), null),
            Entry("b", day, null),
            Entry("a", day.AddDays(-1), new DateTime(2026, 10, 21, 21, 0, 0, DateTimeKind.Utc)),
        };

        Assert.Equal(["a", "b", "c", "d"], CalendarItems.InOrder(entries).Select(i => i.Id));
    }

    private static CalendarItems.Entry Entry(string id, DateOnly day, DateTime? startUtc) => new(
        new(id, Api.Dtos.Calendar.CalendarSource.Event, null, id, "", null, startUtc is null, false,
            null, null, null, null, null, null, null),
        day, startUtc);
}
