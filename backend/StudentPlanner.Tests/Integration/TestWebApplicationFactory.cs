using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentPlanner.Api.Data;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Glavni testni API, zajednički svim integracijskim testovima (IntegrationCollection).
/// Na početku briše i ponovno migrira testnu bazu, pa svako pokretanje testova kreće od čistog
/// stanja. Ostale factory klase koriste istu, već migriranu bazu.
/// </summary>
public sealed class TestWebApplicationFactory : ApiFactoryBase, IAsyncLifetime
{
    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync(); // iste migracije kao razvojna baza, uklj. uloge
    }

    /// <summary>Host gasi WebApplicationFactory.Dispose; ovdje se samo briše mapa sa slikama testova.</summary>
    Task IAsyncLifetime.DisposeAsync()
    {
        try
        {
            if (Directory.Exists(TestStorageUploadsPath))
            {
                Directory.Delete(TestStorageUploadsPath, recursive: true);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Mapu nešto drži (npr. antivirus): testovi su prošli, a ostatke briše sljedeće pokretanje.
        }
        return Task.CompletedTask;
    }
}
