using StudentPlanner.Api.Integrations.GoogleCalendar;

namespace StudentPlanner.Tests.Unit;

/// <summary>OAuth state (PLAN 10.3): nasumičan, i prihvaća se samo kad se točno podudara.</summary>
public sealed class GoogleOAuthStateTests
{
    [Fact]
    public void Create_ReturnsDifferentUrlSafeValuesEachTime()
    {
        var first = GoogleOAuthState.Create();
        var second = GoogleOAuthState.Create();

        Assert.NotEqual(first, second);
        Assert.Equal(43, first.Length); // 32 nasumična bajta u Base64Url bez "=" na kraju
        Assert.Matches("^[A-Za-z0-9_-]+$", first); // sigurno u URL-u i kolačiću
    }

    [Fact]
    public void Matches_SameValue_ReturnsTrue()
    {
        var state = GoogleOAuthState.Create();

        Assert.True(GoogleOAuthState.Matches(state, state));
    }

    [Theory]
    [InlineData("abc", "abd")]
    [InlineData("abc", "abcd")]
    [InlineData("abc", "ABC")]
    [InlineData(null, "abc")]  // nema kolačića
    [InlineData("abc", null)]  // nema state u callbacku
    [InlineData("", "")]
    [InlineData(null, null)]
    public void Matches_DifferentOrMissing_ReturnsFalse(string? expected, string? actual)
    {
        Assert.False(GoogleOAuthState.Matches(expected, actual));
    }
}
