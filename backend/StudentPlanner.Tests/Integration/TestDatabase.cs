using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Connection string testne baze studentplanner_test, iz user-secrets testnog projekta
/// (varijabla okruženja ConnectionStrings__Test ih nadjačava, npr. u CI-ju).
/// </summary>
public static class TestDatabase
{
    private const string TestDatabaseName = "studentplanner_test";

    private static readonly Lazy<string> connectionString = new(Read);

    public static string ConnectionString => connectionString.Value;

    private static string Read()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<ApiFactoryBase>()
            .AddEnvironmentVariables()
            .Build();

        var value = configuration.GetConnectionString("Test")
            ?? throw new InvalidOperationException(
                "Missing ConnectionStrings:Test. In backend/StudentPlanner.Tests run: " +
                "dotnet user-secrets set \"ConnectionStrings:Test\" \"Server=localhost;Port=3306;" +
                "Database=studentplanner_test;User=studentplanner;Password=<lozinka>\"");

        EnsureTestDatabase(value);
        return value;
    }

    /// <summary>
    /// Zaštita: testovi smiju raditi samo na testnoj bazi, jer je na početku brišu.
    /// Pogrešno postavljen string bi inače izbrisao razvojne podatke.
    /// </summary>
    private static void EnsureTestDatabase(string value)
    {
        var database = new MySqlConnectionStringBuilder(value).Database;
        if (!string.Equals(database, TestDatabaseName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"ConnectionStrings:Test must point to database '{TestDatabaseName}', not '{database}'.");
        }
    }
}
