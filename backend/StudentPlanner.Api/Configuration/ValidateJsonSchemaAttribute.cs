using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using StudentPlanner.Api.Services;

namespace StudentPlanner.Api.Configuration;

/// <summary>
/// Provjerava tijelo zahtjeva JSON Schemom PRIJE nego ga ASP.NET pretvori u DTO (PLAN 9.3).
/// Resource filter se izvršava nakon autorizacije (neprijavljeni i dalje dobiju 401), a prije
/// model bindinga. Nevaljano tijelo → 400 ValidationProblemDetails; valjano se vraća na početak,
/// pa DataAnnotations i servis rade kao i bez sheme (dva sloja: oblik pa poslovna pravila).
/// </summary>
/// <remarks>
/// Zahtjev bez JSON Content-Type i tijelo koje uopće nije JSON propuštamo dalje: model binding tada vraća svoju standardnu
/// grešku (415, odnosno 400 uz "$"), isto kao na endpointima bez sheme.
/// </remarks>
[AttributeUsage(AttributeTargets.Method)]
public sealed class ValidateJsonSchemaAttribute(string schemaName) : Attribute, IAsyncResourceFilter
{
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var request = context.HttpContext.Request;
        if (!request.HasJsonContentType())
        {
            await next(); // nije JSON: model binding vraća 415, kao bez sheme
            return;
        }

        request.EnableBuffering(); // tijelo se smije pročitati dvaput (ovdje i u model bindingu)

        JsonDocument? body = null;
        try
        {
            body = await JsonDocument.ParseAsync(request.Body, cancellationToken: context.HttpContext.RequestAborted);
        }
        catch (JsonException)
        {
            // nije JSON — neka odgovori model binding (vidi remarks)
        }
        catch (OperationCanceledException) when (context.HttpContext.RequestAborted.IsCancellationRequested)
        {
            return; // klijent je prekinuo vezu; odgovor nema kome ići, a to nije greška servera
        }
        finally
        {
            request.Body.Position = 0;
        }

        using (body)
        {
            if (body is not null)
            {
                var validator = context.HttpContext.RequestServices.GetRequiredService<JsonSchemaValidator>();
                var errors = validator.Validate(schemaName, body.RootElement);
                if (errors.Count > 0)
                {
                    context.Result = ValidationProblem(context.HttpContext, errors);
                    return;
                }
            }
        }

        await next();
    }

    // Isti oblik i zaglavlja kao automatska 400 greška [ApiController]-a (type, title, traceId).
    private static ObjectResult ValidationProblem(HttpContext httpContext, IReadOnlyDictionary<string, string[]> errors)
    {
        var modelState = new ModelStateDictionary();
        foreach (var (field, messages) in errors)
        {
            foreach (var message in messages)
            {
                modelState.AddModelError(field, message);
            }
        }

        var factory = httpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problem = factory.CreateValidationProblemDetails(httpContext, modelState, StatusCodes.Status400BadRequest);
        return new ObjectResult(problem)
        {
            StatusCode = StatusCodes.Status400BadRequest,
            ContentTypes = { "application/problem+json" },
        };
    }
}
