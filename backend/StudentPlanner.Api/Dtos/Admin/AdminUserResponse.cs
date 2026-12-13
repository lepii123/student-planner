namespace StudentPlanner.Api.Dtos.Admin;

/// <summary>Korisnik u administraciji (GET /admin/users, odgovor na promjene); nikad cijeli AppUser.</summary>
public sealed record AdminUserResponse(
    string Id,
    string Email,
    string DisplayName,
    string Role,
    bool IsActive,
    DateTime CreatedAtUtc);
