namespace StudentPlanner.Tests.Integration;

/// <summary>
/// API s lažnim React buildom u privremenom webrootu (D62): index.html i jedna skripta u assets/.
/// Mapa je ispod zajedničke privremene mape testova, pa se briše kao i slike obavijesti.
/// </summary>
public sealed class SpaFactory : ApiFactoryBase
{
    public const string IndexMarker = "<title>spa-test</title>";
    public const string AssetUrl = "/assets/app-abc123.js";
    public const string AssetContent = "console.log('spa-test')";

    private readonly string webRoot = CreateWebRoot();

    protected override string WebRootPath => webRoot;

    private static string CreateWebRoot()
    {
        var root = Path.Combine(TestStorageRoot, $"wwwroot-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(root, "assets"));
        File.WriteAllText(Path.Combine(root, "index.html"), $"<!doctype html>{IndexMarker}");
        File.WriteAllText(Path.Combine(root, AssetUrl.TrimStart('/')), AssetContent);
        return root;
    }
}
