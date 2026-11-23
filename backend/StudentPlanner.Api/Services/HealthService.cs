using StudentPlanner.Api.Data;

namespace StudentPlanner.Api.Services;

/// <summary>Provjere zdravlja aplikacije (za sada: dostupnost baze).</summary>
public sealed class HealthService(AppDbContext db, ILogger<HealthService> logger)
{
    public async Task<bool> IsDatabaseAvailableAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await db.Database.CanConnectAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Npr. pogrešna lozinka ili baza nije pokrenuta — health tada javlja 503.
            // (Nedostajući connection string ne dolazi ovamo: baca se već pri stvaranju
            // AppDbContexta, pa ga GlobalExceptionHandler vraća kao 500 — greška konfiguracije.)
            logger.LogWarning(ex, "Provjera veze s bazom nije uspjela.");
            return false;
        }
    }
}
