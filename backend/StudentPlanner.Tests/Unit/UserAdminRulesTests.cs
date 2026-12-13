using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Pravila upravljanja korisnicima (PLAN 10.2, D54): ne sebi, barem jedan aktivan Admin.</summary>
public sealed class UserAdminRulesTests
{
    [Theory]
    [InlineData("Student", true)]
    [InlineData("Urednik", true)]
    [InlineData("Admin", true)]
    [InlineData("admin", false)]   // točan naziv, kao u Roles
    [InlineData("Editor", false)]
    [InlineData("", false)]
    public void IsKnownRole(string role, bool expected) => Assert.Equal(expected, UserAdminRules.IsKnownRole(role));

    [Fact]
    public void RoleChange_OtherUser_Allowed() =>
        Assert.Null(UserAdminRules.CheckRoleChange(false, Roles.Student, Roles.Editor, true, 1));

    [Fact]
    public void RoleChange_SameRole_IsNotAChange_EvenForSelf() =>
        Assert.Null(UserAdminRules.CheckRoleChange(true, Roles.Admin, Roles.Admin, true, 1));

    [Theory]
    [InlineData("Student")]
    [InlineData("Urednik")]
    public void RoleChange_Self_Conflict(string newRole) =>
        Assert.Equal(UserAdminRules.SelfRoleChange,
            UserAdminRules.CheckRoleChange(true, Roles.Admin, newRole, true, 5));

    [Fact]
    public void RoleChange_LastActiveAdmin_Conflict() =>
        Assert.Equal(UserAdminRules.LastActiveAdmin,
            UserAdminRules.CheckRoleChange(false, Roles.Admin, Roles.Student, true, 1));

    [Fact]
    public void RoleChange_AdminWhenOthersRemain_Allowed() =>
        Assert.Null(UserAdminRules.CheckRoleChange(false, Roles.Admin, Roles.Student, true, 2));

    [Fact]
    public void RoleChange_InactiveAdmin_DoesNotCountAsRemoving() =>
        Assert.Null(UserAdminRules.CheckRoleChange(false, Roles.Admin, Roles.Student, false, 1));

    [Fact]
    public void RoleChange_ToAdmin_Allowed() =>
        Assert.Null(UserAdminRules.CheckRoleChange(false, Roles.Student, Roles.Admin, true, 1));

    [Fact]
    public void ActiveChange_SameValue_IsNotAChange() =>
        Assert.Null(UserAdminRules.CheckActiveChange(true, Roles.Admin, true, true, 1));

    [Fact]
    public void ActiveChange_DeactivateSelf_Conflict() =>
        Assert.Equal(UserAdminRules.SelfDeactivation,
            UserAdminRules.CheckActiveChange(true, Roles.Admin, true, false, 5));

    [Fact]
    public void ActiveChange_DeactivateLastActiveAdmin_Conflict() =>
        Assert.Equal(UserAdminRules.LastActiveAdmin,
            UserAdminRules.CheckActiveChange(false, Roles.Admin, true, false, 1));

    [Theory]
    [InlineData("Student", true, false, 1)]  // deaktivacija studenta
    [InlineData("Admin", true, false, 2)]    // ostaje drugi aktivan Admin
    [InlineData("Admin", false, true, 1)]    // aktivacija Admina
    [InlineData("Urednik", false, true, 1)]  // aktivacija urednika
    public void ActiveChange_Allowed(string role, bool currentlyActive, bool newActive, int activeAdmins) =>
        Assert.Null(UserAdminRules.CheckActiveChange(false, role, currentlyActive, newActive, activeAdmins));
}
