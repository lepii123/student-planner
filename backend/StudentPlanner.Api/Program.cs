using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Middleware;
using StudentPlanner.Api.Models;
using StudentPlanner.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Servisi (dependency injection) ---

builder.Services.AddControllers(options =>
{
    // API vraća samo JSON: uklanjamo text/plain i text/json formatere, pa i OpenAPI
    // dokument navodi samo application/json. Greške i dalje idu kao application/problem+json.
    options.OutputFormatters.RemoveType<StringOutputFormatter>();
    options.OutputFormatters.OfType<SystemTextJsonOutputFormatter>().Single()
        .SupportedMediaTypes.Remove("text/json");

    // Svaki endpoint može vratiti 500 (GlobalExceptionHandler) — dokumentirano globalno.
    options.Filters.Add(new ProducesResponseTypeAttribute(
        typeof(ProblemDetails), StatusCodes.Status500InternalServerError, "application/problem+json"));
});

// EF Core + MySQL (Oracle provider: UseMySQL, "MySQL" velikim slovima).
// Connection string se čita tek kad zatreba (ne pri pokretanju), da ga testovi mogu podmetnuti.
builder.Services.AddDbContext<AppDbContext>((services, options) =>
{
    var connectionString = services.GetRequiredService<IConfiguration>().GetConnectionString("Default")
        ?? throw new InvalidOperationException(
            "Missing ConnectionStrings:Default. Set it with dotnet user-secrets (see README).");
    options.UseMySQL(connectionString);
});

// Identity: korisnici i uloge u našoj bazi, lozinke hashirane, prijava kolačićem (PLAN 10.1).
builder.Services
    .AddIdentity<AppUser, IdentityRole>(options =>
    {
        // Lozinka: najmanje 8 znakova, barem jedan broj i jedno slovo (slovo: LetterPasswordValidator).
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddPasswordValidator<LetterPasswordValidator>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "StudentPlanner.Auth";
    options.Cookie.HttpOnly = true;                              // JavaScript ga ne može pročitati
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Secure na https-u (D22)
    // API vraća 401/403 umjesto preusmjeravanja na stranicu za prijavu.
    options.Events.OnRedirectToLogin = ApiCookieEvents.RespondUnauthorized;
    options.Events.OnRedirectToAccessDenied = ApiCookieEvents.RespondForbidden;
});

// Globalni [Authorize]: svaki endpoint traži prijavu, osim onih s [AllowAnonymous] (PLAN 10.3).
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<HealthService>();
builder.Services.AddScoped<AuthService>();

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
    // Dokumentacija je javna (samo u razvoju), pa je izuzeta iz globalnog [Authorize].
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous(); // sučelje na /scalar
}
else
{
    // U razvoju se backend vrti na http-u iza Vite proxyja, pa preusmjeravanje samo smeta.
    app.UseHttpsRedirection();
}

app.UseAuthentication(); // čita kolačić -> HttpContext.User
app.UseAuthorization();  // provjerava [Authorize] / fallback policy

app.MapControllers();

app.Run();
