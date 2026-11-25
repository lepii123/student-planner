using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Auth;

/// <summary>
/// Tijelo POST /api/v1/auth/register. Oblik provjeravaju atributi ([ApiController] sam vraća 400);
/// pravila lozinke (PLAN 10.1) provjerava Identity u servisu.
/// </summary>
public sealed record RegisterRequest(
    // Samo engleska slova, brojke i . _ - + @ (D24) — isti skup koji Identity dopušta u korisničkom
    // imenu, a ono je kod nas jednako e-mailu. Bez č/ć/š/ž i razmaka.
    [Required, EmailAddress, StringLength(256)]
    [RegularExpression(EmailAllowedCharacters.Pattern, ErrorMessage = EmailAllowedCharacters.ErrorMessage)]
    string Email,
    [Required, StringLength(100)] string Password,
    [Required, StringLength(100)] string DisplayName);
