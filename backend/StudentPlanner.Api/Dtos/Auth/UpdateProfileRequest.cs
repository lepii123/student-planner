using System.ComponentModel.DataAnnotations;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Dtos.Auth;

/// <summary>
/// Tijelo PUT /api/v1/auth/me (PLAN 9.2, D61): ime i vremenska zona. E-mail, lozinka i uloga se
/// ovdje ne mijenjaju. Valjanost zone (IANA, npr. "Europe/Zagreb") provjerava TimeZoneRules.
/// </summary>
public sealed record UpdateProfileRequest(
    // Isto kao kod registracije; [Required] odbija i ime od samih razmaka.
    [Required, StringLength(100)] string DisplayName,
    [Required, StringLength(TimeZoneRules.MaxIdLength)] string TimeZoneId);
