namespace StudentPlanner.Api.Models;

/// <summary>Nazivi uloga (PLAN 10.2) na jednom mjestu, da se ne pišu kao stringovi po kodu.</summary>
public static class Roles
{
    public const string Student = "Student";
    public const string Editor = "Urednik";
    public const string Admin = "Admin";

    /// <summary>Za [Authorize(Roles = Roles.EditorOrAdmin)]: zarez znači "bilo koja od navedenih".</summary>
    public const string EditorOrAdmin = Editor + "," + Admin;
}
