using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StudentPlanner.Api.Dtos.Auth;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Deaktivacija i promjena uloge djeluju na već prijavljenog korisnika (PLAN 10.2, 10.4):
/// nakon promjene security stampa stari kolačić prestaje vrijediti. Testni API provjerava
/// kolačić pri svakom zahtjevu (ImmediateSessionCheckFactory); u aplikaciji je to svake minute.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class SessionInvalidationTests(
    TestWebApplicationFactory mainFactory,
    ImmediateSessionCheckFactory factory) : IClassFixture<ImmediateSessionCheckFactory>
{
    [Fact]
    public void Application_ChecksSessionEveryMinute()
    {
        var options = mainFactory.Services.GetRequiredService<IOptions<SecurityStampValidatorOptions>>().Value;

        Assert.Equal(TimeSpan.FromMinutes(1), options.ValidationInterval);
    }

    [Fact]
    public async Task DeactivatedUser_LosesAccess()
    {
        var (client, email) = await LoggedInClientAsync(Roles.Student);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/auth/me")).StatusCode);

        // Ovako će deaktivaciju raditi admin (Faza 5): IsActive = false + novi security stamp.
        await TestUsers.ChangeAsync(factory.Services, email, async (userManager, user) =>
        {
            user.IsActive = false;
            await userManager.UpdateAsync(user);
            await userManager.UpdateSecurityStampAsync(user);
        });

        var response = await client.GetAsync("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task RoleChange_EndsExistingSession_NewLoginHasNewRole()
    {
        var (client, email) = await LoggedInClientAsync(Roles.Student);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/v1/test/admin-only")).StatusCode);

        // Promjena uloge zamjenjuje staru (točno jedna uloga) i mijenja security stamp.
        await TestUsers.ChangeAsync(factory.Services, email, async (userManager, user) =>
        {
            await userManager.RemoveFromRoleAsync(user, Roles.Student);
            await userManager.AddToRoleAsync(user, Roles.Admin);
            await userManager.UpdateSecurityStampAsync(user);
        });

        // Stari kolačić više ne vrijedi: korisnik je odjavljen.
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/auth/me")).StatusCode);

        // Nakon ponovne prijave kolačić nosi novu ulogu.
        (await TestUsers.LoginAsync(client, email)).EnsureSuccessStatusCode();
        var adminResponse = await client.GetAsync("/api/v1/test/admin-only");
        var me = await client.GetFromJsonAsync<MeResponse>("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.OK, adminResponse.StatusCode);
        Assert.Equal(Roles.Admin, me?.Role);
    }

    private async Task<(HttpClient Client, string Email)> LoggedInClientAsync(string role)
    {
        var client = factory.CreateApiClient();
        var email = await TestUsers.CreateAsync(factory.Services, role);
        (await TestUsers.LoginAsync(client, email)).EnsureSuccessStatusCode();
        return (client, email);
    }
}
