using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Calendar;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>GET /api/v1/calendar: spajanje izvora, oblik stavki, rubovi raspona i validacija (PLAN 7.5, 9.2, D43).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class CalendarEndpointsTests(TestWebApplicationFactory factory)
{
    private static DateTime Utc(string value) => DateTime.SpecifyKind(DateTime.Parse(value), DateTimeKind.Utc);

    [Fact]
    public async Task Week_ContainsEventsDeadlinesAndLectures_InOrder()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await CalendarApi.CreateSemesterAsync(client);
        var courseId = await ScheduleApi.NewCourseAsync(client, semester.Id);
        var slot = await ScheduleApi.CreateAsync(client, courseId, ScheduleApi.Request(Weekday.Monday, "10:15", "12:00"));
        var training = await EventApi.CreateAsync(client, EventApi.Request(
            start: Utc("2026-10-20T15:00:00"), end: Utc("2026-10-20T16:30:00")));
        var homework = await TaskApi.CreateAsync(client, TaskApi.Request(
            "Zadaća", TaskType.Assignment, courseId: courseId, dueDate: new DateOnly(2026, 10, 21)));
        var exam = await TaskApi.CreateAsync(client, TaskApi.Request(
            "Ispit", TaskType.Exam, dueDate: new DateOnly(2026, 10, 22), dueTime: new TimeOnly(9, 15)));

        var calendar = await CalendarApi.GetAsync(client, "2026-10-19", "2026-10-26");

        Assert.Equal(
            [$"slot:{slot.Id}:2026-10-19", $"event:{training.Id}", $"task:{homework.Id}", $"task:{exam.Id}"],
            calendar.Items.Select(i => i.Id));
        Assert.Equal(GoogleSourceStatus.NotConnected, calendar.Sources.Google);

        var lecture = calendar.Items[0];
        Assert.Equal(CalendarSource.Lecture, lecture.Source);
        Assert.Equal("Baze podataka", lecture.Title);
        Assert.Equal("2026-10-19T08:15:00Z", lecture.Start);               // 10:15 ljetno (+02:00)
        Assert.Equal("2026-10-19T10:00:00Z", lecture.End);
        Assert.Equal((false, false, slot.Id), (lecture.AllDay, lecture.Editable, lecture.SourceId));
        Assert.Equal((courseId, "#6C5DD3"), (lecture.CourseId, lecture.Color));
        Assert.Equal((ScheduleKind.Lecture, "D-101"), (lecture.Kind, lecture.Location));

        var ownEvent = calendar.Items[1];
        Assert.Equal((CalendarSource.Event, "Trening", true), (ownEvent.Source, ownEvent.Title, ownEvent.Editable));
        Assert.Equal(("2026-10-20T15:00:00Z", "2026-10-20T16:30:00Z"), (ownEvent.Start, ownEvent.End));
        Assert.Equal((EventCategory.SportHealth, (string?)null), (ownEvent.Category, ownEvent.Color));

        var allDayDeadline = calendar.Items[2];
        Assert.Equal((CalendarSource.Deadline, "Zadaća — BP"), (allDayDeadline.Source, allDayDeadline.Title));
        Assert.Equal(("2026-10-21", (string?)null, true), (allDayDeadline.Start, allDayDeadline.End, allDayDeadline.AllDay));
        Assert.Equal(("#6C5DD3", TaskItemStatus.Todo, true),
            (allDayDeadline.Color, allDayDeadline.Status, allDayDeadline.IsOverdue));
        // IsOverdue: rok 21. 10. 2026. je prošao jer se testovi pokreću nakon tog datuma (stvarni sat).

        var timedDeadline = calendar.Items[3];
        Assert.Equal(("Ispit", "2026-10-22T07:15:00Z", false), (timedDeadline.Title, timedDeadline.Start, timedDeadline.AllDay));
        Assert.Null(timedDeadline.Color);                                   // bez kolegija
    }

    [Fact]
    public async Task Lectures_KeepLocalTimeAfterDstChange()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client, (await CalendarApi.CreateSemesterAsync(client)).Id);
        await ScheduleApi.CreateAsync(client, courseId, ScheduleApi.Request(Weekday.Friday, "10:00", "12:00"));

        var calendar = await CalendarApi.GetAsync(client, "2026-10-19", "2026-11-02");

        // Petak 23. 10. je ljetno (+02:00), petak 30. 10. zimsko (+01:00); lokalno oba u 10:00.
        Assert.Equal(["2026-10-23T08:00:00Z", "2026-10-30T09:00:00Z"], calendar.Items.Select(i => i.Start));
    }

    [Fact]
    public async Task Lectures_OnlyDuringSemester_AndByRecurrence()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client, (await CalendarApi.CreateSemesterAsync(client)).Id);
        await ScheduleApi.CreateAsync(client, courseId,
            ScheduleApi.Request(Weekday.Monday, recurrence: ScheduleRecurrence.EvenWeeks));

        var start = await CalendarApi.GetAsync(client, "2026-09-28", "2026-10-26");
        var end = await CalendarApi.GetAsync(client, "2027-01-04", "2027-02-02");

        // Parni tjedni. Početak: 28. 9. je prije nastave ("0. tjedan"), 12. 10. je 2. tjedan, a 26. 10.
        // (4.) je izvan raspona. Kraj: 4. 1. (14.) i 18. 1. (16., zadnji); 1. 2. bi bio 18., ali je
        // poslije kraja nastave (24. 1.).
        Assert.Equal(["2026-10-12T08:15:00Z"], start.Items.Select(i => i.Start));
        Assert.Equal(["2027-01-04T09:15:00Z", "2027-01-18T09:15:00Z"], end.Items.Select(i => i.Start));
    }

    [Fact]
    public async Task Order_ByLocalDay_AllDayFirst()
    {
        // 22. 10. po Zagrebu (+02:00): 00:30 lokalno je još 21. 10. u UTC-u, ali pripada danu 22. 10.,
        // pa ide iza cjelodnevnog roka tog dana; 23:00 lokalno 21. 10. ide ispred njega.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var lateEvening = await EventApi.CreateAsync(client, EventApi.Request(
            "Kasno navečer", start: Utc("2026-10-21T21:00:00"), end: Utc("2026-10-21T21:30:00")));
        var afterMidnight = await EventApi.CreateAsync(client, EventApi.Request(
            "Iza ponoći", start: Utc("2026-10-21T22:30:00"), end: Utc("2026-10-21T23:00:00")));
        var deadline = await TaskApi.CreateAsync(client, TaskApi.Request(dueDate: new DateOnly(2026, 10, 22)));

        var calendar = await CalendarApi.GetAsync(client, "2026-10-19", "2026-10-26");

        Assert.Equal([$"event:{lateEvening.Id}", $"task:{deadline.Id}", $"event:{afterMidnight.Id}"],
            calendar.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task Lectures_FromEverySemesterOverlappingRange()
    {
        // Zimski završava u nedjelju 24. 1. 2027., ljetni počinje u ponedjeljak 15. 2. 2027.; raspon
        // obuhvaća kraj jednog i početak drugog (D43: ne samo trenutni semestar).
        var client = await TestUsers.LoggedInClientAsync(factory);
        var winterCourse = await ScheduleApi.NewCourseAsync(client, (await CalendarApi.CreateSemesterAsync(client)).Id);
        var summer = await SemesterApi.CreateAsync(client, "Ljetni semestar 2026./2027.", "2027-02-15", "2027-06-06");
        var summerCourse = await ScheduleApi.NewCourseAsync(client, summer.Id);
        var winterSlot = await ScheduleApi.CreateAsync(client, winterCourse, ScheduleApi.Request(Weekday.Monday));
        var summerSlot = await ScheduleApi.CreateAsync(client, summerCourse, ScheduleApi.Request(Weekday.Monday));

        var calendar = await CalendarApi.GetAsync(client, "2027-01-18", "2027-02-22");

        Assert.Equal([$"slot:{winterSlot.Id}:2027-01-18", $"slot:{summerSlot.Id}:2027-02-15"],
            calendar.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task RangeStartingOnLastSemesterDay_IncludesThatDay()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client, (await CalendarApi.CreateSemesterAsync(client)).Id);
        var slot = await ScheduleApi.CreateAsync(client, courseId, ScheduleApi.Request(Weekday.Sunday));

        var calendar = await CalendarApi.GetAsync(client, CalendarApi.SemesterEnd, "2027-01-31");

        Assert.Equal([$"slot:{slot.Id}:2027-01-24"], calendar.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task Events_OverlappingRangeEdges()
    {
        // Raspon počinje u ponoć 19. 10. po Zagrebu = 18. 10. u 22:00 UTC.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var overMidnight = await EventApi.CreateAsync(client, EventApi.Request(
            "Preko ponoći", start: Utc("2026-10-18T20:00:00"), end: Utc("2026-10-18T23:00:00")));
        await EventApi.CreateAsync(client, EventApi.Request(
            "Završio prije", start: Utc("2026-10-18T20:00:00"), end: Utc("2026-10-18T22:00:00")));
        var longTrip = await EventApi.CreateAsync(client, EventApi.Request(
            "Izlet", start: Utc("2026-10-08T06:00:00"), end: Utc("2026-10-21T18:00:00")));
        await EventApi.CreateAsync(client, EventApi.Request(
            "Počinje nakon", start: Utc("2026-10-25T23:00:00"), end: Utc("2026-10-26T01:00:00")));

        var calendar = await CalendarApi.GetAsync(client, "2026-10-19", "2026-10-26");

        Assert.Equal([$"event:{longTrip.Id}", $"event:{overMidnight.Id}"], calendar.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task Deadlines_ExcludeCancelled_IncludeCompleted()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var due = new DateOnly(2026, 10, 21);
        var completed = await TaskApi.CreateAsync(client, TaskApi.Request("Gotovo", dueDate: due));
        var cancelled = await TaskApi.CreateAsync(client, TaskApi.Request("Otkazano", dueDate: due));
        await TaskApi.CreateAsync(client, TaskApi.Request("Bez roka"));
        await TaskApi.CreateAsync(client, TaskApi.Request("Na dan 'to'", dueDate: new DateOnly(2026, 10, 26)));
        await TaskApi.ChangeStatusAsync(client, completed.Id, TaskItemStatus.Completed);
        await TaskApi.ChangeStatusAsync(client, cancelled.Id, TaskItemStatus.Cancelled);

        var calendar = await CalendarApi.GetAsync(client, "2026-10-19", "2026-10-26");

        var item = Assert.Single(calendar.Items);
        Assert.Equal((completed.Id, TaskItemStatus.Completed, false), (item.SourceId, item.Status, item.IsOverdue));
    }

    [Fact]
    public async Task Json_UsesReadableEnums()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        await EventApi.CreateAsync(client, EventApi.Request(
            start: Utc("2026-10-20T15:00:00"), end: Utc("2026-10-20T16:00:00")));

        var json = await client.GetStringAsync($"{CalendarApi.Url}?from=2026-10-19&to=2026-10-26");

        Assert.Contains("\"source\":\"event\"", json);
        Assert.Contains("\"category\":\"sportHealth\"", json);
        Assert.Contains("\"sources\":{\"google\":\"notConnected\",\"googleFetchedAtUtc\":null}", json);
    }

    [Theory]
    [InlineData("?to=2026-10-26", "From")]
    [InlineData("?from=2026-10-19", "To")]
    [InlineData("?from=abc&to=2026-10-26", "From")]
    [InlineData("?from=2026-10-19&to=2026-10-19", "To")]     // prazan raspon
    [InlineData("?from=2026-10-19&to=2026-10-12", "To")]     // obrnut
    [InlineData("?from=2026-10-01&to=2026-12-03", "To")]     // 63 dana
    [InlineData("?from=1999-12-01&to=1999-12-08", "From")]   // izvan 2000–2100
    public async Task InvalidRange_Returns400(string query, string field)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.GetAsync(CalendarApi.Url + query);

        Assert.Equal([field], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task SixtyTwoDays_IsAllowed()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.GetAsync($"{CalendarApi.Url}?from=2026-10-01&to=2026-12-02");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty((await response.Content.ReadFromJsonAsync<CalendarResponse>())!.Items);
    }

    [Fact]
    public async Task WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync($"{CalendarApi.Url}?from=2026-10-19&to=2026-10-26");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
