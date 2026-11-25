using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Lockout: 5 krivih lozinki zaredom zaključava račun na 5 minuta (PLAN 10.1).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class LoginLockoutTests(TestWebApplicationFactory factory)
{
    private const int MaxFailedAttempts = 5;

    [Fact]
    public async Task Login_AfterFiveWrongPasswords_Returns429EvenWithCorrectPassword()
    {
        var client = factory.CreateApiClient();
        var email = await TestUsers.CreateAsync(factory.Services, Roles.Student);

        // Prva četiri promašaja: obična greška prijave.
        for (var attempt = 1; attempt < MaxFailedAttempts; attempt++)
        {
            var wrong = await TestUsers.LoginAsync(client, email, "kriva123");
            Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        }

        // Peti promašaj zaključava račun.
        var fifth = await TestUsers.LoginAsync(client, email, "kriva123");
        // I točna lozinka sada ne prolazi. Ovaj zahtjev čita LockoutEnd iz baze, pa ujedno
        // dokazuje da Oracleov provider ispravno čita DateTimeOffset stupac (usp. D20).
        var correct = await TestUsers.LoginAsync(client, email);

        Assert.Equal(HttpStatusCode.TooManyRequests, fifth.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, correct.StatusCode);
        Assert.Equal("application/problem+json", correct.Content.Headers.ContentType?.MediaType);
        var problem = await correct.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(429, problem?.Status);
        Assert.Equal("Too Many Requests", problem?.Title);
        // Retry-After: preostalo vrijeme zaključavanja (oko 5 minuta), da frontend kaže "za 5 minuta".
        // Gornja granica 301: stupac LockoutEnd pamti cijele sekunde, a MySQL pri upisu zaokružuje
        // (ne odsijeca), pa kraj može biti do pola sekunde kasnije; server sekunde zaokružuje naviše.
        var retryAfter = correct.Headers.RetryAfter?.Delta;
        Assert.NotNull(retryAfter);
        Assert.InRange(retryAfter.Value.TotalSeconds, 240, 301);
    }

    [Fact]
    public async Task Login_DeactivatedAccount_DoesNotCountFailedAttempts()
    {
        var client = factory.CreateApiClient();
        var email = await TestUsers.CreateAsync(factory.Services, Roles.Student);
        await SetActiveAsync(email, isActive: false);

        // Deaktiviran račun odbija se prije provjere lozinke, pa se promašaji ne broje.
        for (var attempt = 1; attempt <= MaxFailedAttempts; attempt++)
        {
            await TestUsers.LoginAsync(client, email, "kriva123");
        }
        await SetActiveAsync(email, isActive: true);

        var response = await TestUsers.LoginAsync(client, email);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode); // nije zaključan
    }

    [Fact]
    public async Task Login_SuccessfulLogin_ResetsFailedAttemptCounter()
    {
        var client = factory.CreateApiClient();
        var email = await TestUsers.CreateAsync(factory.Services, Roles.Student);

        // 4 promašaja, uspješna prijava (brojač se vraća na 0), pa opet 4 promašaja.
        for (var attempt = 1; attempt < MaxFailedAttempts; attempt++)
        {
            await TestUsers.LoginAsync(client, email, "kriva123");
        }
        Assert.Equal(HttpStatusCode.OK, (await TestUsers.LoginAsync(client, email)).StatusCode);
        for (var attempt = 1; attempt < MaxFailedAttempts; attempt++)
        {
            await TestUsers.LoginAsync(client, email, "kriva123");
        }

        var response = await TestUsers.LoginAsync(client, email);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // --- pomoćne metode ---

    private Task SetActiveAsync(string email, bool isActive) =>
        TestUsers.ChangeAsync(factory.Services, email, async (userManager, user) =>
        {
            user.IsActive = isActive;
            await userManager.UpdateAsync(user);
        });
}
