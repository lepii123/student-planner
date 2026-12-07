using System.Net;
using System.Net.Http.Json;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Vlasništvo rasporeda (PLAN 10.4, 8.4): termin nema UserId, pa se štiti preko kolegija.
/// Tuđi kolegij → 404 na svakom endpointu; termin drugog kolegija pod mojim URL-om → 404;
/// tuđi podaci ostaju netaknuti.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class ScheduleOwnershipTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task OtherUser_GetsNotFoundOnEveryEndpoint_AndCannotChangeAnything()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(ownerClient);
        var slot = await ScheduleApi.CreateAsync(ownerClient, courseId);
        var slotUrl = ScheduleApi.Url(courseId, slot.Id);

        var responses = new[]
        {
            await otherClient.GetAsync(ScheduleApi.Url(courseId)),
            await otherClient.PostAsJsonAsync(ScheduleApi.Url(courseId), ScheduleApi.Request()),
            await otherClient.GetAsync(slotUrl),
            await otherClient.PutAsJsonAsync(slotUrl, ScheduleApi.Request(location: "Preuzeto")),
            await otherClient.DeleteAsync(slotUrl),
        };

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        var unchanged = (await ScheduleApi.ListAsync(ownerClient, courseId)).Single();
        Assert.Equal(slot, unchanged);
    }

    [Fact]
    public async Task SlotOfAnotherCourse_IsNotFoundUnderOtherCourseUrl()
    {
        // Oba kolegija su njegova, ali termin pripada samo jednom: URL mora odgovarati stvarnom kolegiju.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var (courseId, otherCourseId) = await ScheduleApi.TwoCoursesAsync(client);
        var slot = await ScheduleApi.CreateAsync(client, courseId);
        var wrongUrl = ScheduleApi.Url(otherCourseId, slot.Id);

        var responses = new[]
        {
            await client.GetAsync(wrongUrl),
            await client.PutAsJsonAsync(wrongUrl, ScheduleApi.Request(location: "Premješteno")),
            await client.DeleteAsync(wrongUrl),
        };

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal(slot, (await ScheduleApi.ListAsync(client, courseId)).Single());
        Assert.Empty(await ScheduleApi.ListAsync(client, otherCourseId));
    }

    [Fact]
    public async Task NonExistingCourse_Returns404()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.GetAsync(ScheduleApi.Url(999999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Create_IgnoresCourseIdAndIdInBody()
    {
        // Mass assignment: kolegij dolazi iz URL-a, Id iz baze; podmetnuta polja se ignoriraju.
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var ownerCourseId = await ScheduleApi.NewCourseAsync(ownerClient);
        var otherCourseId = await ScheduleApi.NewCourseAsync(otherClient);

        var response = await otherClient.PostAsJsonAsync(ScheduleApi.Url(otherCourseId), new
        {
            dayOfWeek = "monday",
            startTime = "10:00",
            endTime = "12:00",
            kind = "lecture",
            recurrence = "weekly",
            courseId = ownerCourseId,
            id = 424242,
        });

        response.EnsureSuccessStatusCode();
        var slot = (await ScheduleApi.ListAsync(otherClient, otherCourseId)).Single();
        Assert.NotEqual(424242, slot.Id);
        Assert.Empty(await ScheduleApi.ListAsync(ownerClient, ownerCourseId));
    }
}
