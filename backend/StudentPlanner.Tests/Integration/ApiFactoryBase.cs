using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StudentPlanner.Api.Integrations.GoogleCalendar;
using StudentPlanner.Api.Middleware;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// Zajednička osnova svih testnih API-ja: cijeli API u memoriji (bez pravog porta), spojen na
/// testnu bazu, s postavkama prilagođenim testovima. Izvedene klase mijenjaju samo ono što im treba.
/// </summary>
public abstract class ApiFactoryBase : WebApplicationFactory<Program>
{
    protected virtual string ConnectionString => TestDatabase.ConnectionString;

    /// <summary>
    /// Privremena mapa za slike obavijesti: nova za svako pokretanje testova, zajednička svim testnim
    /// API-jima tog pokretanja. Briše je TestWebApplicationFactory na kraju; ostatke ranijih
    /// (npr. prekinutih) pokretanja briše ResetTestStorage na početku.
    /// </summary>
    protected static readonly string TestStorageUploadsPath = ResetTestStorage();

    /// <summary>
    /// Webroot testnog API-ja. Zadano mapa koja ne postoji: testovi ne ovise o tome je li netko
    /// izgradio React u pravi wwwroot (D62). SpaFactory podmeće mapu s lažnim buildom.
    /// </summary>
    protected virtual string WebRootPath => Path.Combine(TestStorageRoot, "no-wwwroot");

    /// <summary>Zajednička mapa svih privremenih datoteka testova (briše se na početku pokretanja).</summary>
    protected static string TestStorageRoot => Path.GetDirectoryName(TestStorageUploadsPath)!;

    private static string ResetTestStorage()
    {
        var root = Path.Combine(Path.GetTempPath(), "studentplanner-tests");
        try
        {
            if (Directory.Exists(root))
            {
                Directory.Delete(root, recursive: true);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Npr. datoteku drži drugo pokretanje testova: nova mapa ispod je ionako zasebna.
        }
        return Path.Combine(root, $"uploads-{Guid.NewGuid():N}");
    }

    /// <summary>HttpClient kakav šalje naš frontend: s X-Requested-With, bez praćenja preusmjeravanja.</summary>
    public HttpClient CreateApiClient()
    {
        // Bez automatskog praćenja preusmjeravanja, da se eventualni 302 vidi u testu.
        var client = CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        client.DefaultRequestHeaders.Add(
            RequireXRequestedWithMiddleware.HeaderName, RequireXRequestedWithMiddleware.ExpectedValue);
        return client;
    }

    /// <summary>Dodatne postavke za pojedinu factory (nadjačavaju zadane ispod).</summary>
    protected virtual void AddSettings(IDictionary<string, string?> settings)
    {
    }

    /// <summary>Dodatne zamjene servisa za pojedinu factory.</summary>
    protected virtual void ConfigureServices(IServiceCollection services)
    {
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var settings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:Default"] = ConnectionString,
            ["DemoUsers:Enabled"] = "false",                 // testovi sami stvaraju korisnike
            ["RateLimiting:Auth:PermitLimit"] = "100000",    // inače bi testovi udarili u limit
            // Slike obavijesti u privremenu mapu, ne u storage/uploads razvojnog backenda.
            ["Storage:UploadsPath"] = TestStorageUploadsPath,
            // Lažne Google postavke: testovi nikad ne koriste prave iz user-secrets (Google je FakeGoogleOAuthClient).
            ["Google:ClientId"] = TestGoogle.ClientId,
            ["Google:ClientSecret"] = "test-client-secret",
            ["Google:RedirectUri"] = TestGoogle.RedirectUri,
        };
        AddSettings(settings);

        // Webroot bez pravog React builda (D62). U Developmentu ASP.NET pravi wwwroot dodaje i kroz
        // manifest "static web assets" (nastaje pri buildu), pa i njega treba zamijeniti nepostojećim.
        builder.UseWebRoot(WebRootPath);
        builder.UseSetting(WebHostDefaults.StaticWebAssetsKey, Path.Combine(TestStorageRoot, "no-manifest.json"));

        // Dodaje se nakon API-jevih izvora konfiguracije (appsettings, user-secrets), pa ih nadjačava.
        builder.ConfigureAppConfiguration(config => config.AddInMemoryCollection(settings));

        builder.ConfigureTestServices(services =>
        {
            // Kontroleri iz testnog projekta (npr. AdminOnlyTestController) postoje samo u testovima.
            services.AddControllers().AddApplicationPart(typeof(ApiFactoryBase).Assembly);
            // Lažni Google (D56): nijedan test ne zove pravi Google.
            services.RemoveAll<IGoogleOAuthClient>();
            services.AddSingleton<IGoogleOAuthClient, FakeGoogleOAuthClient>();
            services.RemoveAll<IGoogleEventsClient>();
            services.AddSingleton<IGoogleEventsClient, FakeGoogleEventsClient>();
            ConfigureServices(services);
        });
    }
}
