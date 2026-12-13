using System.Net.Http.Json;
using StudentPlanner.Api.Dtos;
using StudentPlanner.Api.Dtos.Admin;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>Pomoćne metode za upravljanje korisnicima u testovima (D54).</summary>
public static class AdminUserApi
{
    public const string Url = "/api/v1/admin/users";

    public static string RoleUrl(string id) => $"{Url}/{id}/role";

    public static string ActiveUrl(string id) => $"{Url}/{id}/active";

    public static Task<HttpResponseMessage> ChangeRoleAsync(HttpClient admin, string id, string role) =>
        admin.PatchAsJsonAsync(RoleUrl(id), new ChangeRoleRequest(role));

    public static Task<HttpResponseMessage> ChangeActiveAsync(HttpClient admin, string id, bool isActive) =>
        admin.PatchAsJsonAsync(ActiveUrl(id), new ChangeActiveRequest(isActive));

    public static async Task<PagedResponse<AdminUserResponse>> ListAsync(HttpClient admin, string query) =>
        (await admin.GetFromJsonAsync<PagedResponse<AdminUserResponse>>(Url + query))!;

    /// <summary>Prijavljeni Admin i njegov id.</summary>
    public static async Task<(HttpClient Client, string Id)> LoggedInAdminAsync(ApiFactoryBase api)
    {
        var client = api.CreateApiClient();
        var email = await TestUsers.CreateAsync(api.Services, Roles.Admin);
        (await TestUsers.LoginAsync(client, email)).EnsureSuccessStatusCode();
        return (client, await TestUsers.IdOfAsync(api.Services, email));
    }

    /// <summary>Novi korisnik (bez prijave): e-mail i id.</summary>
    public static async Task<(string Email, string Id)> CreateUserAsync(
        ApiFactoryBase api, string role = Roles.Student, string? displayName = null)
    {
        var email = await TestUsers.CreateAsync(api.Services, role, displayName);
        return (email, await TestUsers.IdOfAsync(api.Services, email));
    }
}
