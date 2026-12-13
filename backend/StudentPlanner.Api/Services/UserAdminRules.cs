using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Pravila upravljanja korisnicima (PLAN 10.2, D54): Admin ne mijenja vlastitu ulogu i ne
/// deaktivira sebe, a u sustavu uvijek ostaje barem jedan aktivan Admin. Vraća objašnjenje
/// sukoba (409, engleski, D19) ili null kad je promjena dopuštena. Ista vrijednost nije promjena.
/// </summary>
public static class UserAdminRules
{
    public static readonly IReadOnlyList<string> AllRoles = [Roles.Student, Roles.Editor, Roles.Admin];

    // Frontend (features/admin/users/userErrors.ts) po ovim tekstovima bira hrvatsku poruku za 409;
    // ako se promijene, tamo ih treba uskladiti (inače sučelje prikaže općenitu poruku za oba pravila).
    public const string SelfRoleChange = "You cannot change your own role.";
    public const string SelfDeactivation = "You cannot deactivate yourself.";
    public const string LastActiveAdmin = "There must always be at least one active admin.";

    public static bool IsKnownRole(string role) => AllRoles.Contains(role);

    /// <param name="isSelf">Mijenja li Admin sam sebe.</param>
    /// <param name="isActive">Je li korisnik kojem se mijenja uloga aktivan.</param>
    /// <param name="activeAdminCount">Broj aktivnih Admina prije promjene.</param>
    public static string? CheckRoleChange(
        bool isSelf, string currentRole, string newRole, bool isActive, int activeAdminCount)
    {
        if (currentRole == newRole)
        {
            return null;
        }
        if (isSelf)
        {
            return SelfRoleChange;
        }
        var removesActiveAdmin = currentRole == Roles.Admin && isActive;
        return removesActiveAdmin && activeAdminCount <= 1 ? LastActiveAdmin : null;
    }

    /// <param name="role">Uloga korisnika kojem se mijenja aktivnost.</param>
    public static string? CheckActiveChange(
        bool isSelf, string role, bool currentlyActive, bool newActive, int activeAdminCount)
    {
        if (currentlyActive == newActive)
        {
            return null;
        }
        if (isSelf)
        {
            return SelfDeactivation; // prijavljeni Admin je aktivan, pa promjena može biti samo deaktivacija
        }
        var removesActiveAdmin = role == Roles.Admin && currentlyActive;
        return removesActiveAdmin && activeAdminCount <= 1 ? LastActiveAdmin : null;
    }
}
