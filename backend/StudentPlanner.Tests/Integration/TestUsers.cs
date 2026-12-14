using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Dtos.Auth;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Pomoćne metode za korisnike u testovima. Svaki test radi s vlastitim (nasumičnim) e-mailom,
/// pa testovi ne ovise jedan o drugome iako dijele bazu.
/// </summary>
public static class TestUsers
{
    public const string Password = "lozinka123";

    public static string NewEmail() => $"{Guid.NewGuid():N}@test.hr";

    /// <summary>Stvara korisnika s ulogom izravno u bazi (bez API-ja) i vraća njegov e-mail.</summary>
    public static async Task<string> CreateAsync(IServiceProvider services, string role, string? displayName = null)
    {
        var email = NewEmail();
        await WithUserManagerAsync(services, async userManager =>
        {
            var user = new AppUser { UserName = email, Email = email, DisplayName = displayName ?? "Test " + role };
            EnsureSucceeded(await userManager.CreateAsync(user, Password));
            EnsureSucceeded(await userManager.AddToRoleAsync(user, role));
        });
        return email;
    }

    /// <summary>Mijenja korisnika izravno u bazi (npr. deaktivacija, promjena uloge).</summary>
    public static Task ChangeAsync(
        IServiceProvider services, string email, Func<UserManager<AppUser>, AppUser, Task> change) =>
        WithUserManagerAsync(services, async userManager =>
        {
            var user = await userManager.FindByEmailAsync(email)
                ?? throw new InvalidOperationException($"User {email} not found.");
            await change(userManager, user);
        });

    /// <summary>Id korisnika s danim e-mailom (izravno iz baze).</summary>
    public static async Task<string> IdOfAsync(IServiceProvider services, string email)
    {
        var id = "";
        await ChangeAsync(services, email, (_, user) =>
        {
            id = user.Id;
            return Task.CompletedTask;
        });
        return id;
    }

    public static Task<HttpResponseMessage> LoginAsync(HttpClient client, string email, string password = Password) =>
        client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(email, password));

    /// <summary>Novi korisnik s ulogom i HttpClient na kojem je već prijavljen (svoj kolačić).</summary>
    public static async Task<HttpClient> LoggedInClientAsync(ApiFactoryBase api, string role = Roles.Student)
    {
        var client = api.CreateApiClient();
        var email = await CreateAsync(api.Services, role);
        (await LoginAsync(client, email)).EnsureSuccessStatusCode();
        return client;
    }

    /// <summary>Kao LoggedInClientAsync, uz id korisnika (npr. za provjeru zapisa u bazi).</summary>
    public static async Task<(HttpClient Client, string UserId)> LoggedInWithIdAsync(
        ApiFactoryBase api, string role = Roles.Student)
    {
        var client = api.CreateApiClient();
        var email = await CreateAsync(api.Services, role);
        (await LoginAsync(client, email)).EnsureSuccessStatusCode();
        return (client, await IdOfAsync(api.Services, email));
    }

    private static async Task WithUserManagerAsync(IServiceProvider services, Func<UserManager<AppUser>, Task> action)
    {
        using var scope = services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>());
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
