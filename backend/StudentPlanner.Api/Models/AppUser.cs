using Microsoft.AspNetCore.Identity;

namespace StudentPlanner.Api.Models;

/// <summary>
/// Korisnik aplikacije. IdentityUser već ima Id, Email, UserName, PasswordHash, lockout…;
/// ovdje su samo naša dodatna polja (PLAN 8.1).
/// </summary>
public sealed class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Deaktiviran korisnik se ne može prijaviti (PLAN 10.2).</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>IANA zona za prikaz rokova i rasporeda; zadano Europe/Zagreb.</summary>
    public string TimeZoneId { get; set; } = "Europe/Zagreb";

    public DateTime CreatedAtUtc { get; set; }
}
