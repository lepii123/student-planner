using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Auth;

/// <summary>Tijelo POST /api/v1/auth/login.</summary>
public sealed record LoginRequest(
    [Required, StringLength(256)] string Email,
    [Required, StringLength(100)] string Password);
