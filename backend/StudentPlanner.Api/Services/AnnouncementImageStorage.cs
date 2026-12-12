using Microsoft.Extensions.Options;
using StudentPlanner.Api.Configuration;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Datoteke slika obavijesti na disku (storage/uploads, izvan wwwroot; PLAN 10.3, D53).
/// Ime datoteke je uvijek novo i nasumično (GUID), pa ime koje je poslao klijent nikad ne dolazi
/// do diska (nema "../" ni prepisivanja tuđe datoteke).
/// </summary>
public sealed class AnnouncementImageStorage
{
    /// <summary>Adresa na kojoj se slike poslužuju (Program.cs, iza provjere prijave).</summary>
    public const string UrlPath = "/uploads";

    private readonly ILogger<AnnouncementImageStorage> logger;

    public AnnouncementImageStorage(
        IOptions<StorageOptions> options, IWebHostEnvironment environment, ILogger<AnnouncementImageStorage> logger)
    {
        this.logger = logger;
        DirectoryPath = Path.GetFullPath(options.Value.UploadsPath, environment.ContentRootPath);
        Directory.CreateDirectory(DirectoryPath);
    }

    /// <summary>Puna putanja mape sa slikama.</summary>
    public string DirectoryPath { get; }

    /// <summary>
    /// Sprema sliku pod novim imenom: header su već pročitani prvi bajtovi (provjera tipa), a ostatak
    /// se kopira iz streama. Vraća ime datoteke (npr. "3f2a….png").
    /// </summary>
    public async Task<string> SaveAsync(ReadOnlyMemory<byte> header, Stream rest, string extension)
    {
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var path = Path.Combine(DirectoryPath, fileName);
        try
        {
            await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            await file.WriteAsync(header);
            await rest.CopyToAsync(file);
        }
        catch
        {
            // Prekinut upload ili pun disk: djelomična datoteka ne smije ostati (datoteka je već zatvorena).
            Delete(fileName);
            throw;
        }
        return fileName;
    }

    /// <summary>
    /// Briše sliku ako postoji. Ne ruši zahtjev: obavijest je već spremljena bez slike, a zaostala
    /// datoteka samo zauzima mjesto (zapisuje se u log).
    /// </summary>
    public void Delete(string? fileName)
    {
        // U bazi je uvijek samo ime koje je dao SaveAsync; GetFileName je dodatna zaštita od putanje.
        if (string.IsNullOrEmpty(fileName) || Path.GetFileName(fileName) != fileName)
        {
            return;
        }
        try
        {
            File.Delete(Path.Combine(DirectoryPath, fileName));
        }
        catch (IOException ex)
        {
            logger.LogWarning(ex, "Slika {FileName} nije obrisana", fileName);
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogWarning(ex, "Slika {FileName} nije obrisana", fileName);
        }
    }
}
