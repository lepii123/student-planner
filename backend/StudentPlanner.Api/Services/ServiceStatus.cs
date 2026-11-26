namespace StudentPlanner.Api.Services;

/// <summary>Ishod operacije servisa; kontroler ga pretvara u HTTP status (ApiControllerBase).</summary>
public enum ServiceStatus
{
    /// <summary>200/201/204.</summary>
    Ok,

    /// <summary>404 — ne postoji ILI nije korisnikov (8.4, D8).</summary>
    NotFound,

    /// <summary>409 — sukob s poslovnim pravilom (stanje podataka ne dopušta radnju).</summary>
    Conflict,

    /// <summary>400 — neispravni podaci, s porukama po polju.</summary>
    ValidationFailed,
}
