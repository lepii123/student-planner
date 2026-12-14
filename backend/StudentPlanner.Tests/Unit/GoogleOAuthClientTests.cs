using System.Net;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Integrations.GoogleCalendar;

namespace StudentPlanner.Tests.Unit;

/// <summary>
/// Pravi Google klijent bez mreže: adresa za prijavu (11.2, 11.4) i provjera dane dozvole.
/// Zamjena koda i dohvat e-maila traže pravi Google, pa se provjeravaju ručno.
/// </summary>
public sealed class GoogleOAuthClientTests
{
    private const string ClientId = "client-id.apps.googleusercontent.com";
    private const string RedirectUri = "http://localhost:5173/api/v1/integrations/google/callback";
    private const string CalendarReadonly = "https://www.googleapis.com/auth/calendar.readonly";

    [Fact]
    public void BuildAuthorizationUrl_AsksForReadOnlyCalendarWithRefreshTokenAndState()
    {
        using var client = new GoogleOAuthClient(Options.Create(new GoogleOptions
        {
            ClientId = ClientId,
            ClientSecret = "secret",
            RedirectUri = RedirectUri,
        }), NullLogger<GoogleOAuthClient>.Instance);

        var url = client.BuildAuthorizationUrl("moj-state");

        Assert.Equal("accounts.google.com", url.Host);
        var query = QueryHelpers.ParseQuery(url.Query);
        Assert.Equal(ClientId, query["client_id"]);
        Assert.Equal(RedirectUri, query["redirect_uri"]);
        Assert.Equal("code", query["response_type"]);
        Assert.Equal(CalendarReadonly, query["scope"]); // samo čitanje (11.2)
        // Refresh token se traži i uvijek izdaje (prompt=consent).
        Assert.Equal("offline", query["access_type"]);
        Assert.Equal("consent", query["prompt"]);
        Assert.Equal("moj-state", query["state"]);
        Assert.False(query.ContainsKey("client_secret")); // tajna nikad ne ide u preglednik
    }

    [Theory]
    [InlineData(null, true)]                                    // Google je odgovorio greškom bez statusa
    [InlineData(HttpStatusCode.BadRequest, true)]               // invalid_grant: kod neispravan ili istekao
    [InlineData(HttpStatusCode.Unauthorized, true)]
    [InlineData(HttpStatusCode.TooManyRequests, false)]         // rate limit = nedostupan (11.5)
    [InlineData(HttpStatusCode.InternalServerError, false)]
    [InlineData(HttpStatusCode.ServiceUnavailable, false)]
    public void IsCodeRejected_OnlyClientErrorsExceptRateLimit(HttpStatusCode? status, bool expected)
    {
        Assert.Equal(expected, GoogleOAuthClient.IsCodeRejected(status));
    }

    [Theory]
    [InlineData(CalendarReadonly, true)]
    [InlineData("openid " + CalendarReadonly + " email", true)]
    [InlineData("openid email", false)]                                        // kalendar odznačen
    [InlineData("https://www.googleapis.com/auth/calendar.readonly.x", false)] // samo cijela riječ
    [InlineData("", false)]
    [InlineData(null, false)]
    public void GrantsCalendarRead_ChecksGrantedScopes(string? scope, bool expected)
    {
        Assert.Equal(expected, new GoogleToken("access", "refresh", scope).GrantsCalendarRead);
    }
}
