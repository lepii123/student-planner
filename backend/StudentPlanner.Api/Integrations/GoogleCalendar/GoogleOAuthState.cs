using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;

namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// OAuth "state" (PLAN 10.3, 11.4): nasumična vrijednost koja ide Googleu i vraća se u callbacku.
/// Uz nju se u kolačić sprema "userId:state", zaštićeno kroz Data Protection s rokom od 10 min:
/// kolačić se ne može krivotvoriti ni pročitati, a callback ga prihvaća samo za istog prijavljenog
/// korisnika. Tako napadač ne može podmetnuti svoj callback (CSRF na OAuth tok), a odjava pa
/// prijava drugog korisnika usred povezivanja ne spaja Google račun krivom korisniku (D56).
/// </summary>
public sealed class GoogleOAuthState(IDataProtectionProvider dataProtection)
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    // Namjena odvaja ove ključeve od ostalih (kolačić prijave, refresh token): ono što je zaštićeno
    // za jednu namjenu ne može se otključati za drugu.
    private readonly ITimeLimitedDataProtector protector = dataProtection
        .CreateProtector("StudentPlanner.GoogleCalendar.OAuthState")
        .ToTimeLimitedDataProtector();

    /// <summary>Nova nasumična vrijednost: 32 bajta, Base64Url (sigurno u URL-u).</summary>
    public static string CreateState() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

    /// <summary>Vrijednost kolačića za korisnika i state; vrijedi do expiresAt.</summary>
    public string CreateCookie(string userId, string state, DateTimeOffset expiresAt) =>
        protector.Protect($"{userId}:{state}", expiresAt);

    /// <summary>Kolačić je ispravan, nije istekao, pripada prijavljenom korisniku i nosi isti state.</summary>
    public bool IsValid(string? cookie, string userId, string? state)
    {
        if (string.IsNullOrEmpty(cookie) || string.IsNullOrEmpty(state))
        {
            return false;
        }

        string payload;
        try
        {
            payload = protector.Unprotect(cookie, out _);
        }
        catch (CryptographicException)
        {
            return false; // krivotvoren, oštećen ili istekao
        }

        // State je Base64Url (bez ':'), pa je zadnja ':' granica između userId i state.
        var separator = payload.LastIndexOf(':');
        if (separator < 0 || payload[..separator] != userId)
        {
            return false;
        }
        return Matches(payload[(separator + 1)..], state);
    }

    /// <summary>Usporedba u konstantnom vremenu (ne otkriva preko trajanja koliko se znakova poklapa).</summary>
    private static bool Matches(string expected, string actual) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(actual));
}
