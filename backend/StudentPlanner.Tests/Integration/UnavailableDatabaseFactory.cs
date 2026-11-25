namespace StudentPlanner.Tests.Integration;

/// <summary>
/// API spojen na port na kojem nema baze — simulira ugašen MySQL bez diranja pravog servisa.
/// </summary>
public sealed class UnavailableDatabaseFactory : TestWebApplicationFactory
{
    protected override string ConnectionString =>
        "Server=127.0.0.1;Port=1;Database=studentplanner_test;User=nobody;Password=nobody;Connection Timeout=2";
}
