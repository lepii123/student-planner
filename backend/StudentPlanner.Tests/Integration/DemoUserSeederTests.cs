using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Dtos.Auth;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Demo korisnici za sve tri uloge (PLAN Faza 2.2, D23).</summary>
[Collection(IntegrationCollection.Name)]
public sealed class DemoUserSeederTests(TestWebApplicationFactory factory)
{
    private const string DemoPassword = "demo1234";

    [Fact]
    public async Task Seed_CreatesThreeUsersWithRoles_AndIsIdempotent()
    {
        await DemoUserSeeder.SeedAsync(factory.Services, DemoPassword);
        await DemoUserSeeder.SeedAsync(factory.Services, DemoPassword); // drugi put ne smije ništa duplicirati

        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        foreach (var (email, _, role) in DemoUserSeeder.Users)
        {
            var user = await userManager.FindByEmailAsync(email);
            Assert.NotNull(user);
            Assert.Equal([role], await userManager.GetRolesAsync(user));
        }
        Assert.Equal(3, userManager.Users.Count(u => u.Email!.EndsWith("@studentplanner.hr")));
    }

    [Fact]
    public async Task SeededAdmin_CanLogIn()
    {
        await DemoUserSeeder.SeedAsync(factory.Services, DemoPassword);
        var client = factory.CreateApiClient();

        var response = await TestUsers.LoginAsync(client, "admin@studentplanner.hr", DemoPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<MeResponse>();
        Assert.Equal(Roles.Admin, user?.Role);
    }
}
