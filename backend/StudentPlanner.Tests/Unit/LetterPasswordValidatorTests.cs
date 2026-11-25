using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Tests.Unit;

/// <summary>Lozinka mora imati barem jedno slovo (PLAN 10.1); broj i duljinu provjerava Identity.</summary>
public sealed class LetterPasswordValidatorTests
{
    private readonly LetterPasswordValidator validator = new();

    [Theory]
    [InlineData("lozinka1")]
    [InlineData("12345678a")]
    [InlineData("1234567č")] // i hrvatska slova su slova
    public async Task Validate_WithLetter_Succeeds(string password)
    {
        var result = await validator.ValidateAsync(null!, new AppUser(), password);

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData("12345678")]
    [InlineData("1234-5678!")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Validate_WithoutLetter_FailsWithLetterError(string? password)
    {
        var result = await validator.ValidateAsync(null!, new AppUser(), password);

        Assert.False(result.Succeeded);
        Assert.Equal(LetterPasswordValidator.ErrorCode, Assert.Single(result.Errors).Code);
    }
}
