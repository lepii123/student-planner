using System.Net;

namespace StudentPlanner.Tests.Integration;

/// <summary>Vlasništvo (PLAN 10.4, 8.4): tuđi kolegij i semestar su „nepostojeći“ (404), a tuđe ocjene se ne vide.</summary>
[Collection(IntegrationCollection.Name)]
public sealed class GradeOwnershipTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task OtherUser_CannotGradeOrSeeOwnersCourses()
    {
        var ownerClient = await TestUsers.LoggedInClientAsync(factory);
        var otherClient = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(ownerClient);
        var course = await GradeApi.CourseAsync(ownerClient, semester.Id, "Baze podataka", 6, 4);

        var setResponse = await GradeApi.SetAsync(otherClient, course.Id, 1);
        var summaryResponse = await otherClient.GetAsync($"{GradeApi.SummaryUrl}?semesterId={semester.Id}");
        var otherSummary = await GradeApi.SummaryAsync(otherClient);

        Assert.Equal(HttpStatusCode.NotFound, setResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, summaryResponse.StatusCode);
        Assert.Empty(otherSummary.Courses);
        Assert.Equal(4, (await CourseApi.GetAsync(ownerClient, course.Id)).FinalGrade);     // ocjena nije promijenjena
    }
}
