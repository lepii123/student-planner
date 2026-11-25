namespace StudentPlanner.Api.Dtos.Auth;

/// <summary>Podaci o korisniku koje frontend treba (nikad cijeli AppUser, npr. bez PasswordHasha).</summary>
public sealed record MeResponse(
    string Id,
    string Email,
    string DisplayName,
    string Role,
    string TimeZoneId);
