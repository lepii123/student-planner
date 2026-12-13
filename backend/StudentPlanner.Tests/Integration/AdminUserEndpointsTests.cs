using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Dtos.Admin;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Integration;

/// <summary>Upravljanje korisnicima (PLAN 9.2, 10.2, D54): samo Admin.</summary>
[Collection(IntegrationCollection.Name)]
public sealed class AdminUserEndpointsTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task List_SearchByNameOrEmail_CaseInsensitive_SortedByName()
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var token = Guid.NewGuid().ToString("N")[..10];
        var (zEmail, _) = await AdminUserApi.CreateUserAsync(factory, Roles.Editor, "Zrinka " + token);
        var (aEmail, _) = await AdminUserApi.CreateUserAsync(factory, Roles.Student, "Ana " + token);

        var byName = await AdminUserApi.ListAsync(admin, "?search=" + token.ToUpperInvariant());
        var byEmail = await AdminUserApi.ListAsync(admin, "?search=" + zEmail[..12].ToUpperInvariant());

        Assert.Equal(2, byName.TotalCount);
        Assert.Equal([aEmail, zEmail], byName.Items.Select(u => u.Email));
        Assert.Equal([Roles.Student, Roles.Editor], byName.Items.Select(u => u.Role));
        Assert.All(byName.Items, u => Assert.True(u.IsActive));
        Assert.Equal([zEmail], byEmail.Items.Select(u => u.Email));
    }

    [Fact]
    public async Task List_Paging()
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var token = Guid.NewGuid().ToString("N")[..10];
        await AdminUserApi.CreateUserAsync(factory, displayName: "A " + token);
        var (secondEmail, _) = await AdminUserApi.CreateUserAsync(factory, displayName: "B " + token);

        var page = await AdminUserApi.ListAsync(admin, $"?search={token}&page=2&pageSize=1");

        Assert.Equal((2, 1, 2), (page.Page, page.PageSize, page.TotalCount));
        Assert.Equal([secondEmail], page.Items.Select(u => u.Email));
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    public async Task List_WildcardCharactersAreLiteral(string wildcard)
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var token = Guid.NewGuid().ToString("N")[..10];
        var (literalEmail, _) = await AdminUserApi.CreateUserAsync(factory, displayName: $"a{wildcard}b {token}");
        await AdminUserApi.CreateUserAsync(factory, displayName: $"axb {token}");

        // "%" i "_" ne smiju značiti "bilo što": "a%b" ne smije naći i "axb".
        var page = await AdminUserApi.ListAsync(
            admin, "?search=" + Uri.EscapeDataString($"a{wildcard}b {token}"));

        Assert.Equal([literalEmail], page.Items.Select(u => u.Email));
    }

    [Theory]
    [InlineData("?pageSize=0")]
    [InlineData("?page=1001")]
    public async Task List_InvalidPaging_Returns400(string query)
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);

        var response = await admin.GetAsync(AdminUserApi.Url + query);

        Assert.NotEmpty(await ProblemAssert.ValidationErrorsAsync(response));
    }

    [Theory]
    [InlineData(Roles.Editor)]
    [InlineData(Roles.Admin)]
    [InlineData(Roles.Student)]
    public async Task ChangeRole_ReplacesRole_AndChangesSecurityStamp(string newRole)
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var initialRole = newRole == Roles.Student ? Roles.Editor : Roles.Student;
        var (email, id) = await AdminUserApi.CreateUserAsync(factory, initialRole);
        var stampBefore = await StampAsync(email);

        var response = await AdminUserApi.ChangeRoleAsync(admin, id, newRole);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = (await response.Content.ReadFromJsonAsync<AdminUserResponse>())!;
        Assert.Equal((id, email, newRole), (user.Id, user.Email, user.Role));
        Assert.Equal([newRole], await RolesAsync(email));
        Assert.NotEqual(stampBefore, await StampAsync(email));
    }

    [Fact]
    public async Task ChangeRole_SameRole_Returns200_WithoutNewStamp()
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var (email, id) = await AdminUserApi.CreateUserAsync(factory, Roles.Editor);
        var stampBefore = await StampAsync(email);

        var response = await AdminUserApi.ChangeRoleAsync(admin, id, Roles.Editor);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(stampBefore, await StampAsync(email));
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("Moderator")]
    [InlineData("")]
    public async Task ChangeRole_UnknownRole_Returns400(string role)
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var (email, id) = await AdminUserApi.CreateUserAsync(factory);

        var response = await AdminUserApi.ChangeRoleAsync(admin, id, role);

        Assert.Equal(["Role"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
        Assert.Equal([Roles.Student], await RolesAsync(email));
    }

    [Fact]
    public async Task ChangeRole_MissingRole_Returns400()
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var (_, id) = await AdminUserApi.CreateUserAsync(factory);

        var response = await admin.PatchAsJsonAsync(AdminUserApi.RoleUrl(id), new { });

        Assert.Equal(["Role"], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task ChangeRole_Self_Returns409()
    {
        var (admin, adminId) = await AdminUserApi.LoggedInAdminAsync(factory);

        var response = await AdminUserApi.ChangeRoleAsync(admin, adminId, Roles.Student);

        await AssertConflictAsync(response, UserAdminRules.SelfRoleChange);
    }

    [Fact]
    public async Task ChangeActive_Self_Returns409()
    {
        var (admin, adminId) = await AdminUserApi.LoggedInAdminAsync(factory);

        var response = await AdminUserApi.ChangeActiveAsync(admin, adminId, false);

        await AssertConflictAsync(response, UserAdminRules.SelfDeactivation);
    }

    [Fact]
    public async Task ChangeActive_Deactivate_BlocksLogin_ActivateRestores()
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var (email, id) = await AdminUserApi.CreateUserAsync(factory);

        var deactivated = await AdminUserApi.ChangeActiveAsync(admin, id, false);
        var loginWhileInactive = await TestUsers.LoginAsync(factory.CreateApiClient(), email);
        var activated = await AdminUserApi.ChangeActiveAsync(admin, id, true);
        var loginAfter = await TestUsers.LoginAsync(factory.CreateApiClient(), email);

        Assert.False((await deactivated.Content.ReadFromJsonAsync<AdminUserResponse>())!.IsActive);
        Assert.Equal(HttpStatusCode.Unauthorized, loginWhileInactive.StatusCode);
        Assert.True((await activated.Content.ReadFromJsonAsync<AdminUserResponse>())!.IsActive);
        Assert.Equal(HttpStatusCode.OK, loginAfter.StatusCode);
    }

    [Fact]
    public async Task ChangeActive_SameValue_Returns200_WithoutNewStamp()
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var (email, id) = await AdminUserApi.CreateUserAsync(factory);
        var stampBefore = await StampAsync(email);

        var response = await AdminUserApi.ChangeActiveAsync(admin, id, true);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(stampBefore, await StampAsync(email));
    }

    [Fact]
    public async Task ChangeActive_MissingField_Returns400()
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var (_, id) = await AdminUserApi.CreateUserAsync(factory);

        var response = await admin.PatchAsJsonAsync(AdminUserApi.ActiveUrl(id), new { });

        Assert.NotEmpty(await ProblemAssert.ValidationErrorsAsync(response));
    }

    [Fact]
    public async Task Nonexistent_Returns404()
    {
        var (admin, _) = await AdminUserApi.LoggedInAdminAsync(factory);
        var id = Guid.NewGuid().ToString();

        var role = await AdminUserApi.ChangeRoleAsync(admin, id, Roles.Editor);
        var active = await AdminUserApi.ChangeActiveAsync(admin, id, false);

        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (role.StatusCode, active.StatusCode));
    }

    [Theory]
    [InlineData(Roles.Student)]
    [InlineData(Roles.Editor)]
    public async Task NotAdmin_Returns403(string role)
    {
        var client = await TestUsers.LoggedInClientAsync(factory, role);
        var (_, id) = await AdminUserApi.CreateUserAsync(factory);

        var list = await client.GetAsync(AdminUserApi.Url);
        var change = await AdminUserApi.ChangeRoleAsync(client, id, Roles.Admin);
        var active = await AdminUserApi.ChangeActiveAsync(client, id, false);

        Assert.Equal(
            (HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden),
            (list.StatusCode, change.StatusCode, active.StatusCode));
    }

    [Fact]
    public async Task Anonymous_Returns401()
    {
        var response = await factory.CreateApiClient().GetAsync(AdminUserApi.Url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task AssertConflictAsync(HttpResponseMessage response, string detail)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(detail, (await response.Content.ReadFromJsonAsync<ProblemDetails>())!.Detail);
    }

    private async Task<string?> StampAsync(string email)
    {
        string? stamp = null;
        await TestUsers.ChangeAsync(factory.Services, email, (_, user) =>
        {
            stamp = user.SecurityStamp;
            return Task.CompletedTask;
        });
        return stamp;
    }

    private async Task<IList<string>> RolesAsync(string email)
    {
        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        return await userManager.GetRolesAsync((await userManager.FindByEmailAsync(email))!);
    }
}
