using Microsoft.AspNetCore.Mvc;
using StudentPlanner.Api.Extensions;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Controllers;

/// <summary>
/// Zajednička osnova kontrolera s privatnim podacima: ID prijavljenog korisnika i pretvaranje
/// neuspjelog ishoda servisa u ProblemDetails (404 / 403 / 409 / 400 s greškama po polju).
/// </summary>
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>Vlasnik podataka — uvijek iz kolačića, nikad iz zahtjeva.</summary>
    protected string UserId => User.GetUserId();

    protected ActionResult Failure(ServiceResult result) => result.Status switch
    {
        ServiceStatus.NotFound => Problem(statusCode: StatusCodes.Status404NotFound),
        ServiceStatus.Forbidden => Problem(statusCode: StatusCodes.Status403Forbidden),
        ServiceStatus.Conflict => Problem(statusCode: StatusCodes.Status409Conflict, detail: result.Detail),
        ServiceStatus.ValidationFailed => ValidationFailure(result.Errors),
        _ => throw new InvalidOperationException($"Result {result.Status} is not a failure."),
    };

    // Isti oblik kao greške iz atributa: { errors: { "EndDate": [ … ] } }.
    private ActionResult ValidationFailure(IReadOnlyDictionary<string, string[]> errors)
    {
        foreach (var (field, messages) in errors)
        {
            foreach (var message in messages)
            {
                ModelState.AddModelError(field, message);
            }
        }
        return ValidationProblem(ModelState);
    }
}
