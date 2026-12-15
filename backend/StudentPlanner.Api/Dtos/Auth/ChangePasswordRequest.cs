using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Auth;

/// <summary>
/// Tijelo PUT /api/v1/auth/me/password (D65): trenutna lozinka (potvrda da je to vlasnik računa) i
/// nova. Pravila nove lozinke (PLAN 10.1, kao kod registracije) provjerava Identity u servisu.
/// </summary>
public sealed record ChangePasswordRequest(
    [Required, StringLength(100)] string CurrentPassword,
    [Required, StringLength(100)] string NewPassword);
