using Microsoft.AspNetCore.DataProtection;

namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// Enkripcija refresh tokena prije spremanja u bazu (PLAN 10.3) kroz ASP.NET Data Protection.
/// Ključevi su izvan baze, pa sama kopija baze ne otkriva tokene.
/// </summary>
public sealed class GoogleTokenProtector(IDataProtectionProvider dataProtection)
{
    private readonly IDataProtector protector =
        dataProtection.CreateProtector("StudentPlanner.GoogleCalendar.RefreshToken");

    public string Protect(string refreshToken) => protector.Protect(refreshToken);

    /// <summary>Baca CryptographicException ako je zapis oštećen ili su ključevi izgubljeni.</summary>
    public string Unprotect(string encryptedRefreshToken) => protector.Unprotect(encryptedRefreshToken);
}
