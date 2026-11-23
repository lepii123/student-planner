using Microsoft.EntityFrameworkCore;
using StudentPlanner.Api.Data.Converters;

namespace StudentPlanner.Api.Data;

/// <summary>
/// EF Core "sesija" s bazom: popis tablica (DbSet) i praćenje promjena do SaveChanges().
/// Registrira se kao scoped — jedna instanca po HTTP zahtjevu.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Odluka D20: Oracleov driver DATE/TIME čita kao DateTime/TimeSpan, pa pretvorbu radi EF.
        // Konvencija vrijedi automatski za svako DateOnly/TimeOnly svojstvo (i nullable)
        // u svim entitetima — ne konfigurira se ručno po entitetu.
        configurationBuilder.Properties<DateOnly>()
            .HaveConversion<DateOnlyConverter>()
            .HaveColumnType("date");
        configurationBuilder.Properties<TimeOnly>()
            .HaveConversion<TimeOnlyConverter>()
            .HaveColumnType("time");
    }
}
