using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace StudentPlanner.Tests.Integration;

/// <summary>Zajedničke provjere ProblemDetails odgovora u integracijskim testovima.</summary>
public static class ProblemAssert
{
    /// <summary>
    /// Odgovor je 400 ValidationProblemDetails (application/problem+json); vraća greške po polju
    /// (ključ = naziv svojstva u zahtjevu, npr. "Email"), kako ih frontend čita (D19).
    /// </summary>
    public static async Task<IDictionary<string, string[]>> ValidationErrorsAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        return problem.Errors;
    }
}
