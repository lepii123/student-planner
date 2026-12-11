using System.Net;
using System.Net.Http.Json;
using StudentPlanner.Api.Dtos.Courses;

namespace StudentPlanner.Tests.Integration;

/// <summary>PUT /courses/{id}/grade i GET /grades/summary (PLAN 7.7, 9.2, D47).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class GradeEndpointsTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task SetGrade_SavesAndNullClears()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var course = await CourseApi.CreateAsync(client, (await SemesterApi.CreateAsync(client)).Id);

        var response = await GradeApi.SetAsync(client, course.Id, 4);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var graded = (await response.Content.ReadFromJsonAsync<CourseResponse>())!;
        Assert.Equal((4, course.Name, course.Ects), (graded.FinalGrade, graded.Name, graded.Ects));
        Assert.Equal(4, (await CourseApi.GetAsync(client, course.Id)).FinalGrade);

        (await GradeApi.SetAsync(client, course.Id, null)).EnsureSuccessStatusCode();
        Assert.Null((await CourseApi.GetAsync(client, course.Id)).FinalGrade);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task SetGrade_OutOfRange_Returns400(int grade)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var course = await CourseApi.CreateAsync(client, (await SemesterApi.CreateAsync(client)).Id);

        var response = await GradeApi.SetAsync(client, course.Id, grade);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["FinalGrade"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task SetGrade_MissingField_Returns400AndKeepsGrade()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var course = await GradeApi.CourseAsync(client, (await SemesterApi.CreateAsync(client)).Id, "Fizika", 6, 4);

        var response = await client.PutAsJsonAsync(GradeApi.GradeUrl(course.Id), new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotEmpty(await ProblemAssert.ValidationErrorsAsync(response));
        Assert.Equal(4, (await CourseApi.GetAsync(client, course.Id)).FinalGrade);
    }

    [Fact]
    public async Task SetGrade_UnknownCourse_Returns404()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        Assert.Equal(HttpStatusCode.NotFound, (await GradeApi.SetAsync(client, 999_999, 4)).StatusCode);
    }

    [Fact]
    public async Task Summary_ForSemester_AverageAndEcts()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var semester = await SemesterApi.CreateAsync(client);
        await GradeApi.CourseAsync(client, semester.Id, "Programiranje", 7, 4);
        await GradeApi.CourseAsync(client, semester.Id, "Matematika", 7, 3);
        await GradeApi.CourseAsync(client, semester.Id, "Digitalna logika", 5, 5);
        await GradeApi.CourseAsync(client, semester.Id, "Fizika", 6, 1);
        await GradeApi.CourseAsync(client, semester.Id, "Engleski", 4, null);

        var summary = await GradeApi.SummaryAsync(client, semester.Id);

        Assert.Equal(semester.Id, summary.SemesterId);
        Assert.Equal(3.89m, summary.Average);                                  // 74 / 19
        Assert.Equal((19, 29, 3), (summary.EarnedEcts, summary.EnrolledEcts, summary.PassedCount));
        Assert.Equal(
            ["Digitalna logika", "Engleski", "Fizika", "Matematika", "Programiranje"],
            summary.Courses.Select(c => c.Name));
        var failed = summary.Courses.Single(c => c.Name == "Fizika");
        Assert.Equal((1, false, semester.Name), (failed.FinalGrade, failed.Passed, failed.SemesterName));
        Assert.True(summary.Courses.Single(c => c.Name == "Matematika").Passed);
    }

    [Fact]
    public async Task Summary_Overall_AllSemesters_NewestFirst()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var (currentStart, currentEnd) = SemesterApi.CurrentDates();
        var current = await SemesterApi.CreateAsync(client, "Tekući", currentStart, currentEnd);
        var upcoming = await SemesterApi.CreateAsync(client);                    // za dvije godine
        await GradeApi.CourseAsync(client, current.Id, "Baze podataka", 6, 5);
        await GradeApi.CourseAsync(client, upcoming.Id, "Mreže", 6, null);

        var summary = await GradeApi.SummaryAsync(client);

        Assert.Null(summary.SemesterId);
        Assert.Equal(5.00m, summary.Average);
        Assert.Equal((6, 12), (summary.EarnedEcts, summary.EnrolledEcts));     // upisani i nadolazeći (D47)
        Assert.Equal([upcoming.Id, current.Id], summary.Courses.Select(c => c.SemesterId));
    }

    [Fact]
    public async Task Summary_NoCourses_EmptyWithoutAverage()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var summary = await GradeApi.SummaryAsync(client);

        Assert.Null(summary.Average);
        Assert.Equal((0, 0, 0), (summary.EarnedEcts, summary.EnrolledEcts, summary.PassedCount));
        Assert.Empty(summary.Courses);
    }

    [Fact]
    public async Task Summary_UnknownSemester_Returns404()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.GetAsync($"{GradeApi.SummaryUrl}?semesterId=999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task WithoutLogin_Returns401()
    {
        var anonymous = factory.CreateApiClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync(GradeApi.SummaryUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await GradeApi.SetAsync(anonymous, 1, 4)).StatusCode);
    }
}
