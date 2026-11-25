using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Dtos.Auth;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// /api/v1/auth: registracija, prijava, odjava, trenutni korisnik (PLAN 9.2, 10.1).
/// Svaki test radi s vlastitim (nasumičnim) e-mailom, pa testovi ne ovise jedan o drugome.
/// Svaki HttpClient ima svoj spremnik kolačića — jedan klijent = jedan preglednik.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class AuthEndpointsTests(TestWebApplicationFactory factory)
{
    private const string ValidPassword = "lozinka123";

    [Fact]
    public async Task Register_WithValidData_Returns201WithStudentRole()
    {
        var client = CreateClient();
        var email = NewEmail();

        var response = await client.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterRequest(email, ValidPassword, "Ana Anić"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<MeResponse>();
        Assert.NotNull(user);
        Assert.Equal(email, user.Email);
        Assert.Equal("Ana Anić", user.DisplayName);
        Assert.Equal(Roles.Student, user.Role);
        Assert.Equal("Europe/Zagreb", user.TimeZoneId);
    }

    [Fact]
    public async Task Register_DoesNotLogIn()
    {
        var client = CreateClient();
        await RegisterAsync(client, NewEmail());

        var response = await client.GetAsync("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("lozinkaa", "digit")]    // nema broja (Identity)
    [InlineData("12345678", "letter")]   // nema slova (LetterPasswordValidator)
    [InlineData("loz1", "characters")]   // prekratka
    public async Task Register_WithWeakPassword_Returns400WithPasswordError(string password, string expectedText)
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterRequest(NewEmail(), password, "Ana"));

        var errors = await ReadValidationErrorsAsync(response);
        // Točan ključ: frontend (D19) prema njemu bira polje uz koje prikazuje poruku.
        Assert.Equal(["Password"], errors.Keys);
        Assert.Contains(errors["Password"], message => message.Contains(expectedText, StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("nije-email")]
    [InlineData("ana.anić@test.hr")] // dijakritički znakovi nisu dopušteni (D24)
    [InlineData("šime@test.hr")]
    [InlineData(" ana@test.hr")]     // ni razmak
    public async Task Register_WithInvalidEmail_Returns400WithEmailError(string email)
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterRequest(email, ValidPassword, "Ana"));

        var errors = await ReadValidationErrorsAsync(response);
        Assert.Equal(["Email"], errors.Keys);
    }

    [Fact]
    public async Task Register_WithoutDisplayName_Returns400WithDisplayNameError()
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/auth/register",
            new { email = NewEmail(), password = ValidPassword });

        var errors = await ReadValidationErrorsAsync(response);
        Assert.Equal(["DisplayName"], errors.Keys);
    }

    [Fact]
    public async Task Register_WithTakenEmail_Returns409()
    {
        var client = CreateClient();
        var email = NewEmail();
        await RegisterAsync(client, email);

        var response = await client.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterRequest(email, ValidPassword, "Druga Ana"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Register_SameEmailConcurrently_OneSucceedsOthersGet409()
    {
        // Istovremeni zahtjevi mogu proći provjeru "e-mail već postoji" prije nego što prvi upiše
        // korisnika; tada drugi INSERT odbija jedinstveni indeks u bazi. Nikad ne smije biti 500.
        var email = NewEmail();
        var requests = Enumerable.Range(0, 5).Select(_ => CreateClient().PostAsJsonAsync(
            "/api/v1/auth/register", new RegisterRequest(email, ValidPassword, "Ana")));

        var statuses = (await Task.WhenAll(requests)).Select(response => response.StatusCode).ToList();

        Assert.Equal(1, statuses.Count(status => status == HttpStatusCode.Created));
        Assert.All(statuses.Where(status => status != HttpStatusCode.Created),
            status => Assert.Equal(HttpStatusCode.Conflict, status));
    }

    [Fact]
    public async Task Login_WithCorrectPassword_Returns200AndMeReturnsUser()
    {
        var client = CreateClient();
        var email = NewEmail();
        await RegisterAsync(client, email);

        var login = await LoginAsync(client, email, ValidPassword);
        var me = await client.GetAsync("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        var user = await me.Content.ReadFromJsonAsync<MeResponse>();
        Assert.Equal(email, user?.Email);
        Assert.Equal(Roles.Student, user?.Role);
    }

    [Fact]
    public async Task Login_SetsHttpOnlyLaxCookie()
    {
        var client = CreateClient();
        var email = NewEmail();
        await RegisterAsync(client, email);

        var response = await LoginAsync(client, email, ValidPassword);

        // PLAN 10.1 / D22: HttpOnly i SameSite=Lax; na http-u (test, lokalni razvoj) bez Secure.
        var cookie = response.Headers.GetValues("Set-Cookie")
            .Single(header => header.StartsWith("StudentPlanner.Auth=", StringComparison.Ordinal))
            .ToLowerInvariant();
        Assert.Contains("httponly", cookie);
        Assert.Contains("samesite=lax", cookie);
        Assert.DoesNotContain("secure", cookie);
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        var client = CreateClient();
        var email = NewEmail();
        await RegisterAsync(client, email);

        var response = await LoginAsync(client, email, "kriva123");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Login_WithUnknownEmail_Returns401()
    {
        var response = await LoginAsync(CreateClient(), NewEmail(), ValidPassword);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WhenUserDeactivated_Returns401()
    {
        var client = CreateClient();
        var email = NewEmail();
        await RegisterAsync(client, email);
        await DeactivateAsync(email);

        var response = await LoginAsync(client, email, ValidPassword);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithoutLogin_Returns401ProblemDetailsNotRedirect()
    {
        // CreateClient ne prati preusmjeravanja: 302 bi se ovdje vidio kao 302, ne kao HTML stranica.
        var response = await CreateClient().GetAsync("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Unauthorized", problem?.Title);
    }

    [Fact]
    public async Task Logout_ThenMe_Returns401()
    {
        var client = CreateClient();
        var email = NewEmail();
        await RegisterAsync(client, email);
        await LoginAsync(client, email, ValidPassword);

        var logout = await client.PostAsync("/api/v1/auth/logout", content: null);
        var me = await client.GetAsync("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    [Fact]
    public async Task Logout_WithoutLogin_Returns401()
    {
        var response = await CreateClient().PostAsync("/api/v1/auth/logout", content: null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // --- pomoćne metode ---

    // Bez automatskog praćenja preusmjeravanja, da se eventualni 302 vidi u testu.
    private HttpClient CreateClient() =>
        factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    private static string NewEmail() => $"{Guid.NewGuid():N}@test.hr";

    private static async Task RegisterAsync(HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterRequest(email, ValidPassword, "Test Korisnik"));
        response.EnsureSuccessStatusCode();
    }

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string email, string password) =>
        client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(email, password));

    private static async Task<IDictionary<string, string[]>> ReadValidationErrorsAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        return problem.Errors;
    }

    private async Task DeactivateAsync(string email)
    {
        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = await userManager.FindByEmailAsync(email);
        user!.IsActive = false;
        await userManager.UpdateAsync(user);
    }
}
