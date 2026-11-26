using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>
/// OAuth "state" (PLAN 10.3): nasumična vrijednost koja se prije odlaska na Google spremi u
/// kolačić, a Google je vrati u callbacku. Callback prihvaća samo ako se obje podudaraju — tako
/// napadač ne može podmetnuti svoj callback (CSRF na OAuth tok).
/// </summary>
public static class GoogleOAuthState
{
    public static string Create() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

    /// <summary>Usporedba u konstantnom vremenu (ne otkriva preko trajanja koliko se znakova poklapa).</summary>
    public static bool Matches(string? expected, string? actual)
    {
        if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(actual))
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(actual));
    }
}
