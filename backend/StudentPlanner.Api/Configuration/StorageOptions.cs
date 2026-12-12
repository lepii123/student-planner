namespace StudentPlanner.Api.Configuration;

/// <summary>
/// Gdje se spremaju slike obavijesti (appsettings "Storage", PLAN 10.3). Mapa je izvan wwwroot,
/// pa se slika poslužuje samo kroz /uploads, iza provjere prijave (D53).
/// </summary>
public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>Relativna putanja je u odnosu na mapu projekta (ContentRoot); testovi daju privremenu mapu.</summary>
    public string UploadsPath { get; set; } = "storage/uploads";
}
