namespace StudentPlanner.Api.Configuration;

/// <summary>Demo korisnici (appsettings "DemoUsers"); lozinka samo u user-secrets.</summary>
public sealed class DemoUserOptions
{
    public const string SectionName = "DemoUsers";

    /// <summary>Stvara li se demo korisnike pri pokretanju (uključeno u appsettings.Development.json).</summary>
    public bool Enabled { get; set; }

    /// <summary>Zajednička lozinka demo računa (user-secrets "DemoUsers:Password").</summary>
    public string? Password { get; set; }
}
