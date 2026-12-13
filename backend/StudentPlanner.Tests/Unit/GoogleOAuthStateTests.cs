using Microsoft.AspNetCore.DataProtection;
using StudentPlanner.Api.Integrations.GoogleCalendar;

namespace StudentPlanner.Tests.Unit;

/// <summary>
/// OAuth state (PLAN 10.3, D56): nasumičan, a kolačić vrijedi samo za istog korisnika, isti state
/// i do isteka. EphemeralDataProtectionProvider drži ključeve samo u memoriji.
/// </summary>
public sealed class GoogleOAuthStateTests
{
    private const string UserId = "user-1";

    private readonly GoogleOAuthState oauthState = new(new EphemeralDataProtectionProvider());

    private static DateTimeOffset InTenMinutes => DateTimeOffset.UtcNow.AddMinutes(10);

    [Fact]
    public void CreateState_ReturnsDifferentUrlSafeValuesEachTime()
    {
        var first = GoogleOAuthState.CreateState();
        var second = GoogleOAuthState.CreateState();

        Assert.NotEqual(first, second);
        Assert.Equal(43, first.Length); // 32 nasumična bajta u Base64Url bez "=" na kraju
        Assert.Matches("^[A-Za-z0-9_-]+$", first); // sigurno u URL-u i kolačiću
    }

    [Fact]
    public void IsValid_SameUserAndState_ReturnsTrue()
    {
        var state = GoogleOAuthState.CreateState();
        var cookie = oauthState.CreateCookie(UserId, state, InTenMinutes);

        Assert.True(oauthState.IsValid(cookie, UserId, state));
    }

    [Fact]
    public void Cookie_DoesNotRevealUserOrState()
    {
        var state = GoogleOAuthState.CreateState();

        var cookie = oauthState.CreateCookie(UserId, state, InTenMinutes);

        Assert.DoesNotContain(UserId, cookie);
        Assert.DoesNotContain(state, cookie);
    }

    [Theory]
    [InlineData("user-2")]   // drugi korisnik se prijavio usred povezivanja
    [InlineData("user-10")]  // nije dovoljan isti početak
    [InlineData("user")]
    public void IsValid_OtherUser_ReturnsFalse(string otherUserId)
    {
        var state = GoogleOAuthState.CreateState();
        var cookie = oauthState.CreateCookie(UserId, state, InTenMinutes);

        Assert.False(oauthState.IsValid(cookie, otherUserId, state));
    }

    [Theory]
    [InlineData("podmetnuti")]
    [InlineData("")]
    [InlineData(null)]  // nema state u callbacku
    public void IsValid_WrongOrMissingState_ReturnsFalse(string? state)
    {
        var cookie = oauthState.CreateCookie(UserId, GoogleOAuthState.CreateState(), InTenMinutes);

        Assert.False(oauthState.IsValid(cookie, UserId, state));
    }

    [Fact]
    public void IsValid_StateWithExtraCharacters_ReturnsFalse()
    {
        var state = GoogleOAuthState.CreateState();
        var cookie = oauthState.CreateCookie(UserId, state, InTenMinutes);

        Assert.False(oauthState.IsValid(cookie, UserId, state + "x"));
        Assert.False(oauthState.IsValid(cookie, UserId, state[..^1]));
    }

    [Theory]
    [InlineData(null)]  // nema kolačića
    [InlineData("")]
    [InlineData("nije-zasticeno")]
    public void IsValid_MissingOrForgedCookie_ReturnsFalse(string? cookie)
    {
        Assert.False(oauthState.IsValid(cookie, UserId, GoogleOAuthState.CreateState()));
    }

    [Fact]
    public void IsValid_TamperedCookie_ReturnsFalse()
    {
        var state = GoogleOAuthState.CreateState();
        var cookie = oauthState.CreateCookie(UserId, state, InTenMinutes);
        var tampered = cookie[..^2] + (cookie[^2] == 'A' ? "B" : "A") + cookie[^1];

        Assert.False(oauthState.IsValid(tampered, UserId, state));
    }

    [Fact]
    public void IsValid_ExpiredCookie_ReturnsFalse()
    {
        var state = GoogleOAuthState.CreateState();
        var cookie = oauthState.CreateCookie(UserId, state, DateTimeOffset.UtcNow.AddSeconds(-1));

        Assert.False(oauthState.IsValid(cookie, UserId, state));
    }

    [Fact]
    public void IsValid_CookieFromOtherKeys_ReturnsFalse()
    {
        var state = GoogleOAuthState.CreateState();
        var other = new GoogleOAuthState(new EphemeralDataProtectionProvider());
        var cookie = other.CreateCookie(UserId, state, InTenMinutes);

        Assert.False(oauthState.IsValid(cookie, UserId, state));
    }
}
