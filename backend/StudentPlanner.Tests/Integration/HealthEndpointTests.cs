using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// GET /api/v1/health: uspjeh s dostupnom bazom i 503 kad baza nije dostupna.
/// Endpoint je javan, pa testovi namjerno nemaju prijavu.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class HealthEndpointTests(
    TestWebApplicationFactory factory,
    UnavailableDatabaseFactory unavailableFactory)
    : IClassFixture<UnavailableDatabaseFactory>
{
    private const string HealthUrl = "/api/v1/health";

    [Fact]
    public async Task Get_WhenDatabaseAvailable_Returns200WithOkStatus()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync(HealthUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<HealthResponse>();
        Assert.Equal(new HealthResponse(Status: "ok", Database: "ok"), body);
    }

    [Fact]
    public async Task Get_WhenDatabaseUnavailable_Returns503ProblemDetails()
    {
        var client = unavailableFactory.CreateClient();

        var response = await client.GetAsync(HealthUrl);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(503, problem.Status);
        Assert.Equal("Service Unavailable", problem.Title);
        // Samo naša poruka — interna poruka MySQL drivera ne smije procuriti klijentu (PLAN 10).
        Assert.Equal("Database is unavailable.", problem.Detail);
    }
}
