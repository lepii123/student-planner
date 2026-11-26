namespace StudentPlanner.Tests.Integration;

/// <summary>API bez Google postavki (prazan ClientId), za test odgovora 503.</summary>
public sealed class GoogleNotConfiguredFactory : ApiFactoryBase
{
    protected override void AddSettings(IDictionary<string, string?> settings) =>
        settings["Google:ClientId"] = string.Empty;
}
