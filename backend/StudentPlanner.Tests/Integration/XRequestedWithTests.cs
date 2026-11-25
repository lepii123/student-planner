using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Auth;
using StudentPlanner.Api.Middleware;

namespace StudentPlanner.Tests.Integration;

/// <summary>CSRF zaštita: zahtjevi koji mijenjaju podatke traže X-Requested-With (PLAN 10.1).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class XRequestedWithTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Post_WithoutHeader_Returns400ProblemDetails()
    {
        var client = factory.CreateClient(); // namjerno BEZ X-Requested-With

        var response = await client.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest(TestUsers.NewEmail(), TestUsers.Password));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains(RequireXRequestedWithMiddleware.HeaderName, problem?.Detail);
    }

    [Fact]
    public async Task Post_WithWrongHeaderValue_Returns400()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(RequireXRequestedWithMiddleware.HeaderName, "fetch");

        var response = await client.PostAsync("/api/v1/auth/logout", content: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("PUT", "/api/v1/auth/logout")]
    [InlineData("PATCH", "/api/v1/auth/logout")]
    [InlineData("DELETE", "/api/v1/auth/logout")]
    [InlineData("post", "/api/v1/auth/logout")]  // mala slova u metodi
    [InlineData("POST", "/API/v1/auth/logout")]  // velika slova u putanji
    [InlineData("POST", "/nepostojece")]          // vrijedi za sve putanje, ne samo /api
    public async Task DataChangingRequest_WithoutHeader_Returns400(string method, string path)
    {
        var client = factory.CreateClient();

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), path));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_WithHeader_ReachesEndpoint()
    {
        var response = await TestUsers.LoginAsync(factory.CreateApiClient(), TestUsers.NewEmail());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode); // prošao je do provjere lozinke
    }

    [Fact]
    public async Task Get_WithoutHeader_IsAllowed()
    {
        var response = await factory.CreateClient().GetAsync("/api/v1/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
