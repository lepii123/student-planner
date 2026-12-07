using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Schedule;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>/api/v1/courses/{id}/schedule: CRUD, poredak, oblik JSON-a i validacija (PLAN 7.5, 8.1, 9.2).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class ScheduleEndpointsTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Create_Returns201WithLocationAndData()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);

        var response = await client.PostAsJsonAsync(ScheduleApi.Url(courseId), ScheduleApi.Request(
            Weekday.Wednesday, "08:15", "10:00", ScheduleKind.Lab, ScheduleRecurrence.OddWeeks, "  Lab 3 "));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var slot = (await response.Content.ReadFromJsonAsync<ScheduleSlotResponse>())!;
        Assert.Equal(ScheduleApi.Url(courseId, slot.Id), response.Headers.Location?.AbsolutePath);
        Assert.Equal(courseId, slot.CourseId);
        Assert.Equal(Weekday.Wednesday, slot.DayOfWeek);
        Assert.Equal(new TimeOnly(8, 15), slot.StartTime);
        Assert.Equal(new TimeOnly(10, 0), slot.EndTime);
        Assert.Equal(ScheduleKind.Lab, slot.Kind);
        Assert.Equal(ScheduleRecurrence.OddWeeks, slot.Recurrence);
        Assert.Equal("Lab 3", slot.Location); // obrezano
    }

    [Fact]
    public async Task Location_PointsToSlot_ThatGetReturns()
    {
        // GET jednog termina postoji zbog Location zaglavlja (D36): adresa mora stvarno vratiti termin.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var response = await client.PostAsJsonAsync(ScheduleApi.Url(courseId), ScheduleApi.Request());
        var created = (await response.Content.ReadFromJsonAsync<ScheduleSlotResponse>())!;

        var get = await client.GetAsync(response.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.Equal(created, await get.Content.ReadFromJsonAsync<ScheduleSlotResponse>());
    }

    [Fact]
    public async Task Json_UsesReadableEnumsAndLocalTimes()
    {
        // D33: enumi kao tekst; 7.5: vrijeme je lokalno ("10:15:00"), bez datuma i zone.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        await ScheduleApi.CreateAsync(client, courseId, ScheduleApi.Request(
            Weekday.Friday, "10:15", "12:00", ScheduleKind.Exercise, ScheduleRecurrence.EvenWeeks));

        var json = await client.GetStringAsync(ScheduleApi.Url(courseId));

        Assert.Contains("\"dayOfWeek\":\"friday\"", json);
        Assert.Contains("\"startTime\":\"10:15:00\"", json);
        Assert.Contains("\"kind\":\"exercise\"", json);
        Assert.Contains("\"recurrence\":\"evenWeeks\"", json);
    }

    [Fact]
    public async Task Create_AcceptsTimeWithoutSeconds_AndEmptyLocationAsNull()
    {
        // Frontend šalje "HH:mm"; prazna dvorana se sprema kao null.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);

        var response = await client.PostAsJsonAsync(ScheduleApi.Url(courseId), new
        {
            dayOfWeek = "monday",
            startTime = "09:00",
            endTime = "10:30",
            kind = "lecture",
            recurrence = "weekly",
            location = "   ",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var slot = (await ScheduleApi.ListAsync(client, courseId)).Single();
        Assert.Equal(new TimeOnly(10, 30), slot.EndTime);
        Assert.Null(slot.Location);
    }

    [Fact]
    public async Task Times_AreStoredToTheMinute()
    {
        // MySQL TIME zaokružuje dijelove sekunde (23:59:59.9 → 24:00:00, nečitljivo); spremamo na minutu.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);

        var response = await client.PostAsJsonAsync(ScheduleApi.Url(courseId), new
        {
            dayOfWeek = "friday",
            startTime = "22:15:42",
            endTime = "23:59:59.9",
            kind = "lecture",
            recurrence = "weekly",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var slot = (await ScheduleApi.ListAsync(client, courseId)).Single();
        Assert.Equal((new TimeOnly(22, 15), new TimeOnly(23, 59)), (slot.StartTime, slot.EndTime));
    }

    [Fact]
    public async Task Create_SameMinuteAfterTruncation_Returns400WithEndTimeError()
    {
        // 10:00:20–10:00:40 bi nakon skraćivanja na minutu postalo 10:00–10:00.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);

        var response = await client.PostAsJsonAsync(ScheduleApi.Url(courseId),
            ScheduleApi.Request(start: "10:00:20", end: "10:00:40"));

        Assert.Equal(["EndTime"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task List_SortedMondayFirst_ThenByStartTime()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        // Redoslijed unosa namjerno nije redoslijed prikaza; nedjelja mora biti zadnja.
        var sunday = await ScheduleApi.CreateAsync(client, courseId, ScheduleApi.Request(Weekday.Sunday, "08:00", "09:00"));
        var mondayLate = await ScheduleApi.CreateAsync(client, courseId, ScheduleApi.Request(Weekday.Monday, "14:00", "16:00"));
        var tuesday = await ScheduleApi.CreateAsync(client, courseId, ScheduleApi.Request(Weekday.Tuesday, "08:00", "09:00"));
        var mondayEarly = await ScheduleApi.CreateAsync(client, courseId, ScheduleApi.Request(Weekday.Monday, "08:00", "10:00"));

        var list = await ScheduleApi.ListAsync(client, courseId);

        Assert.Equal([mondayEarly.Id, mondayLate.Id, tuesday.Id, sunday.Id], list.Select(s => s.Id));
    }

    [Fact]
    public async Task List_ShowsOnlySlotsOfThatCourse()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var (courseId, otherCourseId) = await ScheduleApi.TwoCoursesAsync(client);
        var slot = await ScheduleApi.CreateAsync(client, courseId);
        await ScheduleApi.CreateAsync(client, otherCourseId);

        var list = await ScheduleApi.ListAsync(client, courseId);

        Assert.Equal([slot.Id], list.Select(s => s.Id));
    }

    [Fact]
    public async Task Update_ChangesAllFields()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var slot = await ScheduleApi.CreateAsync(client, courseId);

        var response = await client.PutAsJsonAsync(ScheduleApi.Url(courseId, slot.Id), ScheduleApi.Request(
            Weekday.Thursday, "12:15", "14:00", ScheduleKind.Seminar, ScheduleRecurrence.EvenWeeks, null));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = (await ScheduleApi.ListAsync(client, courseId)).Single();
        Assert.Equal(Weekday.Thursday, updated.DayOfWeek);
        Assert.Equal(new TimeOnly(12, 15), updated.StartTime);
        Assert.Equal(new TimeOnly(14, 0), updated.EndTime);
        Assert.Equal(ScheduleKind.Seminar, updated.Kind);
        Assert.Equal(ScheduleRecurrence.EvenWeeks, updated.Recurrence);
        Assert.Null(updated.Location);
    }

    [Fact]
    public async Task Delete_Returns204_AndSlotIsGone()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var slot = await ScheduleApi.CreateAsync(client, courseId);

        var delete = await client.DeleteAsync(ScheduleApi.Url(courseId, slot.Id));
        var get = await client.GetAsync(ScheduleApi.Url(courseId, slot.Id));

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Empty(await ScheduleApi.ListAsync(client, courseId));
    }

    [Theory]
    [InlineData("12:00", "10:00")] // kraj prije početka
    [InlineData("10:00", "10:00")] // isto vrijeme
    public async Task Create_EndNotAfterStart_Returns400WithEndTimeError(string start, string end)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);

        var response = await client.PostAsJsonAsync(ScheduleApi.Url(courseId), ScheduleApi.Request(start: start, end: end));

        Assert.Equal(["EndTime"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
        Assert.Empty(await ScheduleApi.ListAsync(client, courseId));
    }

    [Fact]
    public async Task Update_EndNotAfterStart_Returns400_AndChangesNothing()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var slot = await ScheduleApi.CreateAsync(client, courseId);

        var response = await client.PutAsJsonAsync(ScheduleApi.Url(courseId, slot.Id),
            ScheduleApi.Request(start: "12:00", end: "11:00"));

        Assert.Equal(["EndTime"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
        Assert.Equal(slot.EndTime, (await ScheduleApi.ListAsync(client, courseId)).Single().EndTime);
    }

    [Fact]
    public async Task Create_WithoutRequiredFields_Returns400ForEach()
    {
        // Izostavljen dan ili vrijeme ne smije tiho postati "ponedjeljak 00:00".
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);

        var response = await client.PostAsJsonAsync(ScheduleApi.Url(courseId), new { location = "D-101" });

        Assert.Equal(["DayOfWeek", "EndTime", "Kind", "Recurrence", "StartTime"],
            (await ProblemAssert.ValidationErrorsAsync(response)).Keys.Order());
    }

    [Fact]
    public async Task Create_NumberOutsideEnum_Returns400()
    {
        // JSON pretvarač enuma prima i brojeve; [EnumDataType] odbija one kojih nema u enumu.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);

        var response = await client.PostAsJsonAsync(ScheduleApi.Url(courseId), new
        {
            dayOfWeek = 9,
            startTime = "10:00",
            endTime = "12:00",
            kind = "lecture",
            recurrence = "weekly",
        });

        Assert.Equal(["DayOfWeek"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Create_UnknownEnumText_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);

        var response = await client.PostAsJsonAsync(ScheduleApi.Url(courseId), new
        {
            dayOfWeek = "monday",
            startTime = "10:00",
            endTime = "12:00",
            kind = "party",
            recurrence = "weekly",
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Empty(await ScheduleApi.ListAsync(client, courseId));
    }

    [Fact]
    public async Task Create_TooLongLocation_Returns400()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);

        var response = await client.PostAsJsonAsync(ScheduleApi.Url(courseId),
            ScheduleApi.Request(location: new string('x', 101)));

        Assert.Equal(["Location"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task List_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(ScheduleApi.Url(1));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
