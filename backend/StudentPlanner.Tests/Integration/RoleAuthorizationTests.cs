using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Uloge (PLAN 10.2, 10.4): Student na admin endpointu dobiva 403 ProblemDetails, a ne
/// preusmjeravanje. Koristi testni AdminOnlyTestController (pravi admin endpointi su u Fazi 5).
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class RoleAuthorizationTests(TestWebApplicationFactory factory)
{
    private const string AdminOnlyUrl = "/api/v1/test/admin-only";

    [Fact]
    public async Task AdminEndpoint_AsStudent_Returns403ProblemDetails()
    {
        var client = await LoggedInClientAsync(Roles.Student);

        var response = await client.GetAsync(AdminOnlyUrl);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Forbidden", problem?.Title);
    }

    [Fact]
    public async Task AdminEndpoint_AsEditor_Returns403()
    {
        var client = await LoggedInClientAsync(Roles.Editor);

        var response = await client.GetAsync(AdminOnlyUrl);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AdminEndpoint_AsAdmin_Returns200()
    {
        var client = await LoggedInClientAsync(Roles.Admin);

        var response = await client.GetAsync(AdminOnlyUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AdminEndpoint_WithoutLogin_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(AdminOnlyUrl);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<HttpClient> LoggedInClientAsync(string role)
    {
        var client = factory.CreateApiClient();
        var email = await TestUsers.CreateAsync(factory.Services, role);
        (await TestUsers.LoginAsync(client, email)).EnsureSuccessStatusCode();
        return client;
    }
}
