using System.Security.Claims;

namespace StudentPlanner.Api.Extensions;

/// <summary>ID prijavljenog korisnika iz kolačića — jedini izvor UserId-a (8.4, CLAUDE.md).</summary>
public static class ClaimsPrincipalExtensions
{
    public static string GetUserId(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier)
        // Ne može se dogoditi iza [Authorize]; ako se dogodi, to je greška u konfiguraciji (500).
        ?? throw new InvalidOperationException("Authenticated user has no NameIdentifier claim.");
}
