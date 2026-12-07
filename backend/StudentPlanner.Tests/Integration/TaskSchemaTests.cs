using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// POST /tasks se provjerava JSON Schemom prije DTO-a (PLAN 9.3, D38); shema je i na
/// GET /api/v1/schemas/create-task. Tijela su pisana kao sirovi JSON jer se tako vidi što shema
/// hvata, a DataAnnotations ne mogu (nepoznato polje, broj kao tekst).
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class TaskSchemaTests(TestWebApplicationFactory factory)
{
    private const string SchemaUrl = "/api/v1/schemas/create-task";

    [Fact]
    public async Task ValidBody_Returns201()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await PostRawAsync(client, """
            {
              "title": "Kolokvij iz baza",
              "description": null,
              "type": "colloquium",
              "priority": "high",
              "dueDate": "2031-01-20",
              "dueTime": "09:15",
              "estimatedMinutes": 240,
              "subtasks": [ { "title": "Normalizacija" }, { "title": "SQL", "isDone": true } ]
            }
            """);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [InlineData("""{ "type": "exam", "priority": "low" }""", "Title")]                                   // required
    [InlineData("""{ "title": "", "type": "exam", "priority": "low" }""", "Title")]                      // minLength
    [InlineData("""{ "title": "A", "type": "party", "priority": "low" }""", "Type")]                     // enum
    [InlineData("""{ "title": "A", "type": "exam", "priority": 1 }""", "Priority")]                      // broj umjesto imena
    [InlineData("""{ "title": "A", "type": "exam", "priority": "low", "dueDate": "20.01.2031." }""", "DueDate")]
    [InlineData("""{ "title": "A", "type": "exam", "priority": "low", "dueDate": "2031-01-20", "dueTime": "25:00" }""", "DueTime")]
    [InlineData("""{ "title": "A", "type": "exam", "priority": "low", "estimatedMinutes": "90" }""", "EstimatedMinutes")]
    [InlineData("""{ "title": "A", "type": "exam", "priority": "low", "titel": "tipfeler" }""", "Titel")] // additionalProperties
    [InlineData("""{ "title": "A", "type": "exam", "priority": "low", "status": "completed" }""", "Status")] // status nije dio POST-a
    [InlineData("""{ "title": "A", "type": "exam", "priority": "low", "subtasks": [ { "isDone": true } ] }""", "Subtasks[0].Title")]
    [InlineData("""{ "title": "A", "type": "exam", "priority": "low", "courseId": 3000000000 }""", "CourseId")] // > int
    [InlineData("""{ "title": "A", "Type": "exam", "priority": "low" }""", "Type")]                   // D38: imena samo camelCase
    [InlineData("""{ "title": "A", "type": "Exam", "priority": "low" }""", "Type")]                   // ni vrijednosti enuma drukčije pisane
    [InlineData("""{ "title": "A", "type": "exam", "priority": "low", "dueDate": "2031-01-20", "dueTime": "٠٩:١٥" }""", "DueTime")] // samo ASCII znamenke
    [InlineData("""[ "nije objekt" ]""", "$")]
    public async Task InvalidBody_Returns400WithThatField(string body, string field)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await PostRawAsync(client, body);

        Assert.Equal([field], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task SeveralMissingFields_EachGetsItsOwnKey()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await PostRawAsync(client, """{ "description": "Bez naslova" }""");

        Assert.Equal(["Priority", "Title", "Type"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys.Order());
    }

    [Fact]
    public async Task TooManySubtasks_Returns400_AndNothingIsCreated()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var subtasks = string.Join(",", Enumerable.Range(1, 51).Select(i => $$"""{ "title": "Korak {{i}}" }"""));

        var response = await PostRawAsync(client, $$"""{ "title": "A", "type": "exam", "priority": "low", "subtasks": [{{subtasks}}] }""");

        Assert.Equal(["Subtasks"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
        Assert.Equal(0, (await TaskApi.ListAsync(client)).TotalCount);
    }

    [Fact]
    public async Task MalformedJson_Returns400_FromModelBinding()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await PostRawAsync(client, """{ "title": "A", """);

        Assert.Contains("$", (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task NonJsonContentType_Returns415_WithoutSchema()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.PostAsync(TaskApi.Url,
            new StringContent("""{ "title": "" }""", System.Text.Encoding.UTF8, "text/plain"));

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task WhitespaceTitle_PassesSchema_ButDataAnnotationsStillReject()
    {
        // Dva sloja: shema provjerava oblik, a [Required] i dalje odbija naslov od samih razmaka.
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await PostRawAsync(client, """{ "title": "   ", "type": "exam", "priority": "low" }""");

        Assert.Equal(["Title"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task Put_IsNotCheckedBySchema()
    {
        // D38: shema je samo za POST; PUT prima i nepoznato polje (System.Text.Json ga preskače).
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);

        var response = await client.PutAsync($"{TaskApi.Url}/{task.Id}", Json(
            """{ "title": "Izmijenjen", "type": "exam", "priority": "low", "titel": "ignorira se" }"""));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Post_WithoutLogin_Returns401_BeforeSchema()
    {
        var response = await PostRawAsync(factory.CreateApiClient(), "{}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetSchema_ReturnsTheSchemaAsJson()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.GetAsync(SchemaUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var schema = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("https://json-schema.org/draft/2020-12/schema", schema.GetProperty("$schema").GetString());
        Assert.Equal(["priority", "title", "type"],
            schema.GetProperty("required").EnumerateArray().Select(e => e.GetString()).Order());
    }

    [Fact]
    public async Task GetSchema_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(SchemaUrl);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static Task<HttpResponseMessage> PostRawAsync(HttpClient client, string json) =>
        client.PostAsync(TaskApi.Url, Json(json));

    private static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");
}
