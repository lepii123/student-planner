namespace StudentPlanner.Api.Services;

/// <summary>Mogući ishodi promjene profila (vidi ProfileUpdateResult).</summary>
public enum ProfileUpdateStatus
{
    Updated,
    /// <summary>Kolačić je valjan, ali korisnik više ne postoji → 401.</summary>
    UserNotFound,
    /// <summary>Zapis je u međuvremenu promijenio drugi zahtjev (concurrency stamp) → 409.</summary>
    Conflict,
}
