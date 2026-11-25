namespace StudentPlanner.Api.Dtos.Auth;

/// <summary>
/// Dopušteni znakovi u e-mailu pri registraciji (D24). Mora odgovarati Identityjevoj zadanoj
/// postavci User.AllowedUserNameCharacters, jer je korisničko ime = e-mail.
/// </summary>
public static class EmailAllowedCharacters
{
    public const string Pattern = @"^[A-Za-z0-9._+\-@]+$";

    // Engleski kao i ostale poruke API-ja; hrvatski tekst prikazuje frontend (D19).
    public const string ErrorMessage =
        "Email may contain only English letters, digits and the characters . _ - + @";
}
