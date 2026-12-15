using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace StudentPlanner.Api.Configuration;

/// <summary>
/// Rate limiting za /auth/login, /auth/register i PUT /auth/me/password (PLAN 10.1, D65): ugrađeni ASP.NET rate limiter,
/// fiksni prozor po IP adresi. Prekoračenje vraća 429 ProblemDetails.
/// </summary>
public static class AuthRateLimiting
{
    /// <summary>Naziv politike za [EnableRateLimiting(AuthRateLimiting.PolicyName)].</summary>
    public const string PolicyName = "auth";

    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services)
    {
        // Vrijednosti se čitaju iz konfiguracije pri zahtjevu (ne pri pokretanju), pa ih testovi mogu podmetnuti.
        services.AddOptions<AuthRateLimitOptions>().BindConfiguration(AuthRateLimitOptions.SectionName);

        services.AddRateLimiter(options =>
        {
            options.AddPolicy(PolicyName, httpContext =>
            {
                var limits = httpContext.RequestServices.GetRequiredService<IOptions<AuthRateLimitOptions>>().Value;
                var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(clientIp, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = limits.PermitLimit,
                    Window = TimeSpan.FromSeconds(limits.WindowSeconds),
                    QueueLimit = 0, // višak se odmah odbija, ne čeka u redu
                });
            });

            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, _) =>
            {
                // Retry-After: za koliko sekundi se smije ponovno (frontend prema tome bira poruku, D25).
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
                }

                var problemDetailsService = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
                await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = context.HttpContext,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Detail = "Too many requests. Try again later.",
                    },
                });
            };
        });

        return services;
    }
}
