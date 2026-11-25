using Microsoft.AspNetCore.Identity;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Services;

/// <summary>
/// PLAN 10.1 traži "barem jedno slovo i broj". Identity ima ugrađenu provjeru broja (RequireDigit),
/// ali ne i "bilo kojeg slova" (RequireLowercase/RequireUppercase traže točno malo/veliko slovo),
/// pa slovo provjerava ovaj dodatni validator.
/// </summary>
public sealed class LetterPasswordValidator : IPasswordValidator<AppUser>
{
    public const string ErrorCode = "PasswordRequiresLetter";

    public Task<IdentityResult> ValidateAsync(UserManager<AppUser> manager, AppUser user, string? password)
    {
        var result = password is not null && password.Any(char.IsLetter)
            ? IdentityResult.Success
            : IdentityResult.Failed(new IdentityError
            {
                Code = ErrorCode,
                Description = "Passwords must have at least one letter.",
            });

        return Task.FromResult(result);
    }
}
