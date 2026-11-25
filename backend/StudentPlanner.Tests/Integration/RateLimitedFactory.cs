namespace StudentPlanner.Tests.Integration;

/// <summary>API s vrlo malim ograničenjem pokušaja prijave (3 u minuti), samo za test 429.</summary>
public sealed class RateLimitedFactory : ApiFactoryBase
{
    public const int PermitLimit = 3;

    protected override void AddSettings(IDictionary<string, string?> settings) =>
        settings["RateLimiting:Auth:PermitLimit"] = PermitLimit.ToString();
}
