using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySql.Data.MySqlClient;
using StudentPlanner.Api.Data;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Pokreće cijeli API u memoriji (bez pravog porta) i spaja ga na testnu bazu studentplanner_test.
/// Jedna instanca za sve integracijske testove (IntegrationCollection); na početku briše i
/// ponovno migrira testnu bazu, pa svako pokretanje testova kreće od čistog stanja.
/// </summary>
public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string TestDatabaseName = "studentplanner_test";

    private readonly string connectionString = ReadTestConnectionString();

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync(); // iste migracije kao razvojna baza, uklj. uloge
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask; // host gasi WebApplicationFactory.Dispose

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Dodaje se nakon API-jevih izvora konfiguracije, pa nadjačava njegov ConnectionStrings:Default.
        builder.ConfigureAppConfiguration(config => config.AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:Default"] = connectionString }));
    }

    private static string ReadTestConnectionString()
    {
        // User-secrets testnog projekta; varijabla okruženja ConnectionStrings__Test ih nadjačava (npr. CI).
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<TestWebApplicationFactory>()
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("Test")
            ?? throw new InvalidOperationException(
                "Missing ConnectionStrings:Test. In backend/StudentPlanner.Tests run: " +
                "dotnet user-secrets set \"ConnectionStrings:Test\" \"Server=localhost;Port=3306;" +
                "Database=studentplanner_test;User=studentplanner;Password=<lozinka>\"");

        EnsureTestDatabase(connectionString);
        return connectionString;
    }

    /// <summary>
    /// Zaštita: testovi smiju raditi samo na testnoj bazi, jer je na početku brišu.
    /// Pogrešno postavljen string bi inače izbrisao razvojne podatke.
    /// </summary>
    private static void EnsureTestDatabase(string connectionString)
    {
        var database = new MySqlConnectionStringBuilder(connectionString).Database;
        if (!string.Equals(database, TestDatabaseName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"ConnectionStrings:Test must point to database '{TestDatabaseName}', not '{database}'.");
        }
    }
}
