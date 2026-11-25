namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Svi integracijski testovi dijele jedan API i jednu testnu bazu. xUnit klase iz iste kolekcije
/// ne izvodi paralelno, pa se reset baze i testovi međusobno ne gaze.
/// Upotreba: [Collection(IntegrationCollection.Name)] na testnoj klasi.
/// </summary>
[CollectionDefinition(Name)]
public sealed class IntegrationCollection : ICollectionFixture<TestWebApplicationFactory>
{
    public const string Name = "Integration";
}
