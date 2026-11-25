namespace StudentPlanner.Api.Configuration;

/// <summary>Ograničenje broja pokušaja prijave/registracije po IP adresi (appsettings "RateLimiting:Auth").</summary>
public sealed class AuthRateLimitOptions
{
    public const string SectionName = "RateLimiting:Auth";

    /// <summary>Najviše zahtjeva u jednom prozoru.</summary>
    public int PermitLimit { get; set; } = 10;

    /// <summary>Duljina prozora u sekundama.</summary>
    public int WindowSeconds { get; set; } = 60;
}
