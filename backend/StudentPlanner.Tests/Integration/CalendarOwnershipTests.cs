using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Vlasništvo u kalendaru (PLAN 10.4, 8.4): student B u istom rasponu ne vidi ništa od studenta A.</summary>
[Collection(IntegrationCollection.Name)]
public sealed class CalendarOwnershipTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task OtherUser_SeesNoneOfOwnersItems()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(ownerClient, (await CalendarApi.CreateSemesterAsync(ownerClient)).Id);
        await ScheduleApi.CreateAsync(ownerClient, courseId);
        await EventApi.CreateAsync(ownerClient, EventApi.Request(
            start: new DateTime(2026, 10, 20, 15, 0, 0, DateTimeKind.Utc), end: new DateTime(2026, 10, 20, 16, 0, 0, DateTimeKind.Utc)));
        await TaskApi.CreateAsync(ownerClient, TaskApi.Request(courseId: courseId, dueDate: new DateOnly(2026, 10, 21)));

        var owner = await CalendarApi.GetAsync(ownerClient, "2026-10-19", "2026-10-26");
        var other = await CalendarApi.GetAsync(otherClient, "2026-10-19", "2026-10-26");

        Assert.Equal(3, owner.Items.Count);
        Assert.Empty(other.Items);
    }

    [Fact]
    public async Task OtherUser_OwnSemesterDoesNotShowOwnersLectures()
    {
        // Isti datumi semestra kod oba korisnika: predavanja se vežu uz kolegij, ne uz datume.
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var ownerCourse = await ScheduleApi.NewCourseAsync(ownerClient, (await CalendarApi.CreateSemesterAsync(ownerClient)).Id);
        await ScheduleApi.CreateAsync(ownerClient, ownerCourse, ScheduleApi.Request(Weekday.Tuesday));
        var otherCourse = await ScheduleApi.NewCourseAsync(otherClient, (await CalendarApi.CreateSemesterAsync(otherClient)).Id);
        var otherSlot = await ScheduleApi.CreateAsync(otherClient, otherCourse, ScheduleApi.Request(Weekday.Monday));

        var other = await CalendarApi.GetAsync(otherClient, "2026-10-19", "2026-10-26");

        Assert.Equal([$"slot:{otherSlot.Id}:2026-10-19"], other.Items.Select(i => i.Id));
    }
}
