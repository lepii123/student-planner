using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// API spojen na port na kojem nema baze — simulira ugašen MySQL bez diranja pravog servisa.
/// Zaseban od TestWebApplicationFactory jer ne smije pokušati resetirati bazu.
/// </summary>
public sealed class UnavailableDatabaseFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(config => config.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] =
                    "Server=127.0.0.1;Port=1;Database=studentplanner_test;User=nobody;Password=nobody;Connection Timeout=2",
            }));
    }
}
