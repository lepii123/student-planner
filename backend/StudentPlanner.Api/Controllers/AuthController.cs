using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Dtos.Auth;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Registracija, prijava, odjava i trenutni korisnik (PLAN 9.2, 10.1).</summary>
[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType<MeResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<MeResponse>> Register(RegisterRequest request)
    {
        var result = await authService.RegisterAsync(request);

        switch (result.Status)
        {
            case RegisterStatus.EmailTaken:
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    detail: "Email is already registered.");

            case RegisterStatus.ValidationFailed:
                // Isti oblik kao greške iz atributa: { errors: { "Password": [ … ], "Email": [ … ] } }.
                foreach (var (field, messages) in result.Errors!)
                {
                    foreach (var message in messages)
                    {
                        ModelState.AddModelError(field, message);
                    }
                }
                return ValidationProblem(ModelState);

            default:
                // Location pokazuje na profil; dostupan je nakon prijave (registracija ne prijavljuje).
                return Created("/api/v1/auth/me", result.User);
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<MeResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public async Task<ActionResult<MeResponse>> Login(LoginRequest request)
    {
        var user = await authService.LoginAsync(request);
        if (user is null)
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                detail: "Invalid email or password.");
        }

        return Ok(user);
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public async Task<IActionResult> Logout()
    {
        await authService.LogoutAsync();
        return NoContent();
    }

    [HttpGet("me")]
    [ProducesResponseType<MeResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    public async Task<ActionResult<MeResponse>> Me()
    {
        var user = await authService.GetCurrentUserAsync(User);
        if (user is null)
        {
            // Kolačić je valjan, ali korisnik više ne postoji.
            return Problem(statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(user);
    }
}
