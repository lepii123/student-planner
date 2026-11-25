using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Pokreće cijeli API u memoriji (bez pravog porta) i spaja ga na testnu bazu studentplanner_test.
/// Jedna instanca dijeli se među testovima iste klase (IClassFixture).
/// </summary>
public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private const string TestDatabaseName = "studentplanner_test";

    /// <summary>Connection string koji API dobiva umjesto onog iz svojih user-secretsa.</summary>
    protected virtual string ConnectionString => ReadTestConnectionString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Dodaje se nakon API-jevih izvora konfiguracije, pa nadjačava njegov ConnectionStrings:Default.
        builder.ConfigureAppConfiguration(config => config.AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:Default"] = ConnectionString }));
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
    /// Zaštita: testovi smiju raditi samo na testnoj bazi. Kasnije (Faza 3) je brišu i migriraju,
    /// pa bi pogrešno postavljen string izbrisao razvojne podatke.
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
