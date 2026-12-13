namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>Tokeni iz zamjene koda (PLAN 11.4), bez Googleovih tipova.</summary>
/// <param name="AccessToken">Kratkotrajni token za pozive prema Googleu (sat vremena); ne sprema se.</param>
/// <param name="RefreshToken">Dugotrajni token; null ako ga Google nije izdao.</param>
/// <param name="Scope">Dozvole koje je korisnik stvarno dao, odvojene razmakom.</param>
public sealed record GoogleToken(string AccessToken, string? RefreshToken, string? Scope)
{
    /// <summary>
    /// Korisnik je dao dozvolu za čitanje kalendara. Na Googleovu ekranu dozvolu može odznačiti,
    /// pa tok uspije, ali bez kalendara.
    /// </summary>
    public bool GrantsCalendarRead =>
        (Scope ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Contains(GoogleOAuthClient.CalendarReadonlyScope, StringComparer.Ordinal);
}
