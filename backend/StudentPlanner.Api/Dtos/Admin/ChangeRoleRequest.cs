using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Admin;

/// <summary>
/// Tijelo PATCH /admin/users/{id}/role: nova uloga ("Student", "Urednik" ili "Admin", kao u Roles).
/// Nepoznatu ulogu odbija UserAdminService (400 uz Role).
/// </summary>
public sealed record ChangeRoleRequest([Required] string? Role);
