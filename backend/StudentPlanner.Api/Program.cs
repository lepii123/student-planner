using Scalar.AspNetCore;
using StudentPlanner.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// --- Servisi (dependency injection) ---

builder.Services.AddControllers();

// ProblemDetails (RFC 9457) kao jedini oblik greške u API-ju.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// OpenAPI dokument na /openapi/v1.json (ugrađeno u .NET 10).
builder.Services.AddOpenApi();

var app = builder.Build();

// --- HTTP pipeline (redoslijed je bitan: prvi middleware omata sve ostale) ---

// Neuhvaćene iznimke -> GlobalExceptionHandler -> ProblemDetails 500.
app.UseExceptionHandler();

// Odgovori s greškom bez tijela (npr. 404 nepostojeće rute) -> ProblemDetails.
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // sučelje na /scalar
}
else
{
    // U razvoju se backend vrti na http-u iza Vite proxyja, pa preusmjeravanje samo smeta.
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
