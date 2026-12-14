using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Scalar.AspNetCore;
using StudentPlanner.Api.Configuration;
using StudentPlanner.Api.Data;
using StudentPlanner.Api.Integrations.GoogleCalendar;
using StudentPlanner.Api.Middleware;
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

    // Enumi u adresi samo po imenu (?status=inProgress); broj ili "a,b" → 400 (D37).
    // Zamjenjujemo ugrađeni provider na istom mjestu, da redoslijed ostalih ostane isti.
    var enumProvider = options.ModelBinderProviders.OfType<EnumTypeModelBinderProvider>().Single();
    options.ModelBinderProviders[options.ModelBinderProviders.IndexOf(enumProvider)] =
        new StrictEnumModelBinderProvider();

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

// Identity, kolačić, lockout i security stamp (Configuration/IdentitySetup.cs).
builder.Services.AddAppIdentity();

// Globalni [Authorize]: svaki endpoint traži prijavu, osim onih s [AllowAnonymous] (PLAN 10.3).
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

// Ograničenje pokušaja prijave/registracije po IP adresi (Configuration/AuthRateLimiting.cs).
builder.Services.AddAuthRateLimiting();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<HealthService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserClock>();
builder.Services.AddScoped<SemesterService>();
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<ScheduleService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<SubtaskService>();
builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<CalendarService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<GradeService>();
builder.Services.AddScoped<AnnouncementCategoryService>();
builder.Services.AddScoped<AnnouncementService>();
builder.Services.AddScoped<AdminAnnouncementService>();
builder.Services.AddScoped<AnnouncementImageService>();
builder.Services.AddScoped<UserAdminService>();
// Slike obavijesti (D53): mapa iz postavki "Storage", izvan wwwroot.
builder.Services.AddOptions<StorageOptions>().BindConfiguration(StorageOptions.SectionName);
builder.Services.AddSingleton<AnnouncementImageStorage>();
builder.Services.AddSingleton<JsonSchemaValidator>(); // sheme iz Schemas/ (PLAN 9.3)

// Google Calendar (PLAN 11): postavke se čitaju pri prvom korištenju, pa ih testovi mogu podmetnuti.
// Data Protection (enkripcija state-a i refresh tokena) registrira već Identity.
builder.Services.AddOptions<GoogleOptions>().BindConfiguration(GoogleOptions.SectionName);
// Jedan thread-safe flow i jedan Google HTTP klijent za cijelu aplikaciju (singletoni).
builder.Services.AddSingleton<GoogleOAuthClient>();
// Ista instanca i kroz sučelje; DI je pri gašenju dispose-a dvaput, što je bezopasno (Dispose je idempotentan).
builder.Services.AddSingleton<IGoogleOAuthClient>(sp => sp.GetRequiredService<GoogleOAuthClient>());
builder.Services.AddSingleton<IGoogleEventsClient, GoogleEventsClient>();
builder.Services.AddMemoryCache(); // Google događaji 5 min (11.2)
builder.Services.AddSingleton<GoogleOAuthState>();
builder.Services.AddSingleton<GoogleTokenProtector>();
builder.Services.AddScoped<GoogleConnectionService>();
builder.Services.AddScoped<GoogleConnectionStatusService>();
builder.Services.AddScoped<GoogleCalendarSource>();

// ProblemDetails (RFC 9457) kao jedini oblik greške u API-ju.
builder.Services.AddProblemDetails(options =>
    // Okvir ima standardne naslove samo za dio statusa (npr. nema ga za 429); ostali dobivaju
    // standardni engleski naziv statusa ("Too Many Requests") — D19.
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Title ??= ReasonPhrases.GetReasonPhrase(
            context.ProblemDetails.Status ?? context.HttpContext.Response.StatusCode));
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// OpenAPI dokument na /openapi/v1.json (ugrađeno u .NET 10).
builder.Services.AddOpenApi();

// Izgrađeni React iz wwwroot na istoj adresi kao API, ako postoji (D62, Configuration/SpaHosting.cs).
builder.Services.AddSpaHosting();

var app = builder.Build();

// Sheme se učitaju odmah: neispravna shema ruši pokretanje, a ne prvi POST /tasks.
app.Services.GetRequiredService<JsonSchemaValidator>();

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

// React iz wwwroot (samo ako je izgrađen): javne datoteke, zato prije UseAuthorization (D62).
app.UseSpaStaticFiles();

// CSRF zaštita: POST/PUT/PATCH/DELETE bez X-Requested-With -> 400 (PLAN 10.1).
app.UseMiddleware<RequireXRequestedWithMiddleware>();

app.UseAuthentication(); // čita kolačić -> HttpContext.User
app.UseAuthorization();  // provjerava [Authorize] / fallback policy
app.UseRateLimiter();    // [EnableRateLimiting] na login/register -> 429

// Slike obavijesti iz storage/uploads na /uploads (D53). Nakon UseAuthorization, pa vrijedi globalno
// pravilo "samo prijavljeni" (neprijavljeni 401). nosniff: preglednik vjeruje Content-Typeu (prema
// nastavku, koji je odredio server po bajtovima) i ne pokušava datoteku protumačiti kao HTML/skriptu.
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(app.Services.GetRequiredService<AnnouncementImageStorage>().DirectoryPath),
    RequestPath = AnnouncementImageStorage.UrlPath,
    OnPrepareResponse = context =>
    {
        context.Context.Response.Headers.XContentTypeOptions = "nosniff";
        context.Context.Response.Headers.CacheControl = "private, max-age=86400"; // ime se nikad ne ponavlja
    },
});

app.MapControllers();
// Ostale putanje osim /api i /uploads vraćaju index.html, da React rute rade i nakon osvježavanja (D62).
app.MapSpaFallback();

// Demo korisnici (ako su uključeni i lozinka je u user-secrets); ne ruši pokretanje (D23).
await DemoUserSeeder.TrySeedAsync(app.Services);
// Demo podaci za demo studenta (semestri, kolegiji, raspored, zadaci), samo ako ih još nema (D40).
await DemoDataSeeder.TrySeedAsync(app.Services);
// Demo obavijesti demo Urednika, samo ako ih još nema (D50).
await DemoAnnouncementSeeder.TrySeedAsync(app.Services);

app.Run();
