using System.Net;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Izgrađeni React iz wwwroot (D62): React rute vraćaju index.html i neprijavljenom, datoteke iz
/// assets/ se poslužuju, a /api i /uploads se ponašaju kao bez Reacta (JSON, 401/404/405).
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class SpaHostingTests(TestWebApplicationFactory factory, SpaFactory spa)
    : IClassFixture<SpaFactory>
{
    [Theory]
    [InlineData("/")]
    [InlineData("/login")]
    [InlineData("/app/calendar")]
    [InlineData("/app/tasks/5")]
    [InlineData("/admin/users")]
    [InlineData("/ne-postoji")] // React prikaže svoju stranicu 404
    public async Task Get_ReactRoute_Anonymous_ReturnsIndexHtml(string url)
    {
        var response = await spa.CreateApiClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains(SpaFactory.IndexMarker, await response.Content.ReadAsStringAsync());
        Assert.True(response.Headers.CacheControl?.NoCache);
    }

    [Fact]
    public async Task Head_ReactRoute_Anonymous_ReturnsHtmlHeadersWithoutBody()
    {
        var request = new HttpRequestMessage(HttpMethod.Head, "/app/calendar");

        var response = await spa.CreateApiClient().SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Empty(await response.Content.ReadAsByteArrayAsync());
    }

    [Fact]
    public async Task Get_Asset_Anonymous_ReturnsFileWithLongCache()
    {
        var response = await spa.CreateApiClient().GetAsync(SpaFactory.AssetUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/javascript", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(SpaFactory.AssetContent, await response.Content.ReadAsStringAsync());
        Assert.True(response.Headers.CacheControl?.Public);
        Assert.Equal(TimeSpan.FromDays(365), response.Headers.CacheControl?.MaxAge);
        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
    }

    [Fact]
    public async Task Get_MissingAsset_Anonymous_Returns401NotHtml()
    {
        // Putanja s točkom nije React ruta, a datoteke nema: vrijedi globalno pravilo "samo prijavljeni".
        var response = await spa.CreateApiClient().GetAsync("/assets/ne-postoji.js");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("/api")]
    [InlineData("/api/v1/ne-postoji")]
    [InlineData("/API/v1/ne-postoji")]
    [InlineData("/uploads")]
    [InlineData("/uploads/ne-postoji")]
    public async Task Get_UnknownServerRoute_Anonymous_Returns401Json(string url)
    {
        var response = await spa.CreateApiClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("/api/v1/ne-postoji")]
    [InlineData("/uploads/ne-postoji")]
    [InlineData("/uploads/ne-postoji.png")]
    public async Task Get_UnknownServerRoute_LoggedIn_Returns404Json(string url)
    {
        var client = await TestUsers.LoggedInClientAsync(spa);

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Post_ReactRoute_Returns405JsonNotHtml()
    {
        // MapFallbackToFile je registriran samo za GET i HEAD, pa ostale metode dobivaju 405 (ne HTML).
        // Prijavljeni klijent: neprijavljeni bi dobio 401 (globalni [Authorize]), kao i na API-ju.
        var client = await TestUsers.LoggedInClientAsync(spa);

        var response = await client.PostAsync("/app/calendar", content: null);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Delete_ExistingApiRouteWithWrongMethod_Returns405()
    {
        var client = await TestUsers.LoggedInClientAsync(spa);

        var response = await client.DeleteAsync("/api/v1/health");

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Fact]
    public async Task Get_ApiEndpoint_StillReturnsJson()
    {
        var response = await spa.CreateApiClient().GetAsync("/api/v1/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Get_ReactRoute_WithoutBuild_Returns401AsBefore()
    {
        // Bez wwwroot/index.html (razvoj s Viteom) nema fallbacka: nepoznata ruta je i dalje 401.
        var response = await factory.CreateApiClient().GetAsync("/app/calendar");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
