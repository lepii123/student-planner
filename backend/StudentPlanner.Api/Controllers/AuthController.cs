using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Dtos.Auth;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>Registracija, prijava, odjava, trenutni korisnik i profil (PLAN 9.2, 10.1, D61).</summary>
[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting(AuthRateLimiting.PolicyName)]
    [ProducesResponseType<MeResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, "application/problem+json")]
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
    [EnableRateLimiting(AuthRateLimiting.PolicyName)]
    [ProducesResponseType<MeResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, "application/problem+json")]
    public async Task<ActionResult<MeResponse>> Login(LoginRequest request)
    {
        var result = await authService.LoginAsync(request);

        if (result is { Status: LoginStatus.LockedOut, RetryAfter: { } retryAfter })
        {
            // Kao i kod rate limita: za koliko sekundi se smije ponovno (D25).
            Response.Headers.RetryAfter = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
        }

        return result.Status switch
        {
            LoginStatus.Success => Ok(result.User),
            // 429 i za zaključan račun i za rate limit; frontend poruku bira prema Retry-After (D25).
            LoginStatus.LockedOut => Problem(
                statusCode: StatusCodes.Status429TooManyRequests,
                // Bez fiksnog vremena u poruci: preostalo vrijeme je u headeru Retry-After.
                detail: "Account is temporarily locked after too many failed login attempts."),
            _ => Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                detail: "Invalid email or password."),
        };
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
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

    [HttpPut("me")]
    [ProducesResponseType<MeResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<MeResponse>> UpdateMe(UpdateProfileRequest request)
    {
        if (!TimeZoneRules.IsValid(request.TimeZoneId))
        {
            // Isti oblik kao greške iz atributa: { errors: { "TimeZoneId": [ … ] } } (D19).
            ModelState.AddModelError(nameof(UpdateProfileRequest.TimeZoneId), "Unknown IANA time zone.");
            return ValidationProblem(ModelState);
        }

        // Atributi DTO-a provjeravaju se prije ovoga ([ApiController]), pa uz neispravno ime i zonu prvi
        // odgovor javlja samo ime, kao i kod ostalih endpointa s provjerom u kodu (D61).
        var result = await authService.UpdateProfileAsync(User, request);
        return result.Status switch
        {
            ProfileUpdateStatus.Updated => Ok(result.User),
            // Kao GET /auth/me: kolačić je valjan, ali korisnik više ne postoji.
            ProfileUpdateStatus.UserNotFound => Problem(statusCode: StatusCodes.Status401Unauthorized),
            _ => Problem(
                statusCode: StatusCodes.Status409Conflict,
                detail: "The profile was changed by another request."),
        };
    }
}
