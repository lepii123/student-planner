namespace StudentPlanner.Tests.Integration;

/// <summary>API bez Google postavki (prazan ClientId): povezivanje vraća na Postavke s ishodom "unavailable".</summary>
public sealed class GoogleNotConfiguredFactory : ApiFactoryBase
{
    protected override void AddSettings(IDictionary<string, string?> settings) =>
        settings["Google:ClientId"] = string.Empty;
}
