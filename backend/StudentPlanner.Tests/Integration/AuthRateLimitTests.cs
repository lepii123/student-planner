using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Auth;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Rate limiting na prijavi i registraciji (PLAN 10.1). Koristi zaseban API s ograničenjem 3,
/// da ostali testovi ne udare u limit. Baza je već migrirana (IntegrationCollection).
/// Sve je u JEDNOM testu: ograničenje se broji po IP adresi, a u testovima svi zahtjevi dolaze
/// s iste (nepoznate) adrese — dva testa bi trošila iste dozvole i ovisila o redoslijedu izvođenja.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class AuthRateLimitTests(RateLimitedFactory factory) : IClassFixture<RateLimitedFactory>
{
    [Fact]
    public async Task LoginAndRegister_OverSharedLimit_Return429WithRetryAfter()
    {
        var client = factory.CreateApiClient();

        for (var attempt = 1; attempt <= RateLimitedFactory.PermitLimit; attempt++)
        {
            var allowed = await TestUsers.LoginAsync(client, TestUsers.NewEmail());
            Assert.Equal(HttpStatusCode.Unauthorized, allowed.StatusCode); // prođe do provjere lozinke
        }

        var limitedLogin = await TestUsers.LoginAsync(client, TestUsers.NewEmail());
        // Registracija dijeli isto ograničenje s prijavom.
        var limitedRegister = await client.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterRequest(TestUsers.NewEmail(), TestUsers.Password, "Ana"));

        Assert.Equal(HttpStatusCode.TooManyRequests, limitedLogin.StatusCode);
        Assert.Equal("application/problem+json", limitedLogin.Content.Headers.ContentType?.MediaType);
        var problem = await limitedLogin.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Too Many Requests", problem?.Title);
        // Retry-After: koliko sekundi do novog prozora (najviše 60), da frontend može reći "za 1 minutu".
        var retryAfter = limitedLogin.Headers.RetryAfter?.Delta;
        Assert.NotNull(retryAfter);
        Assert.InRange(retryAfter.Value.TotalSeconds, 1, 60);

        Assert.Equal(HttpStatusCode.TooManyRequests, limitedRegister.StatusCode);
    }
}
