using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace StudentPlanner.Api.Middleware;

/// <summary>
/// Hvata svaku neuhvaćenu iznimku iz pipelinea i vraća je kao ProblemDetails (RFC 9457)
/// sa statusom 500. Poziva ga ugrađeni ExceptionHandler middleware (app.UseExceptionHandler()).
/// Klijent nikad ne dobiva stack trace; detalji iznimke idu samo u log.
/// </summary>
public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    IHostEnvironment environment,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Neuhvaćena iznimka za {Method} {Path}",
            httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            // Title i type popunjava okvir standardnim (engleskim) vrijednostima — odluka D19.
            // Poruka iznimke samo u razvoju; u produkciji može otkriti interne detalje.
            Detail = environment.IsDevelopment() ? exception.Message : null,
        };

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }
}
