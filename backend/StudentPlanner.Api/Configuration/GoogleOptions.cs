namespace StudentPlanner.Api.Configuration;

/// <summary>
/// Postavke Google OAuth klijenta (appsettings "Google", PLAN 11.3).
/// ClientId i ClientSecret samo u user-secrets; RedirectUri u appsettings.Development.json.
/// </summary>
public sealed class GoogleOptions
{
    public const string SectionName = "Google";

    public string? ClientId { get; set; }

    public string? ClientSecret { get; set; }

    /// <summary>Mora biti upisan i u Google Consoleu (Authorized redirect URIs), slovo po slovo.</summary>
    public string? RedirectUri { get; set; }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ClientId)
        && !string.IsNullOrWhiteSpace(ClientSecret)
        && !string.IsNullOrWhiteSpace(RedirectUri);
}
