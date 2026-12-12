namespace StudentPlanner.Api.Services;

/// <summary>
/// Pravila za sliku obavijesti (PLAN 10.3, D53): samo JPEG, PNG i WebP, najviše 2 MB.
/// Tip se prepoznaje po prvim bajtovima datoteke ("magic bytes"), ne po nastavku ni po
/// Content-Type, jer oba bira klijent. SVG namjerno nije dopušten: to je tekst (XML) koji može
/// sadržavati skriptu.
/// </summary>
public static class ImageFileRules
{
    public const long MaxBytes = 2 * 1024 * 1024;

    /// <summary>Koliko bajtova s početka datoteke treba za prepoznavanje (WebP: 12).</summary>
    public const int HeaderLength = 12;

    /// <summary>
    /// Nastavak (".jpg", ".png", ".webp") prema prvim bajtovima, ili null ako to nije dopuštena slika.
    /// Nastavak spremljene datoteke uvijek dolazi odavde, pa server sliku šalje s točnim tipom.
    /// </summary>
    public static string? DetectExtension(ReadOnlySpan<byte> header)
    {
        // JPEG: FF D8 FF
        if (header.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
        {
            return ".jpg";
        }
        // PNG: 89 'P' 'N' 'G' \r \n 1A \n
        if (header.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
        {
            return ".png";
        }
        // WebP: "RIFF", 4 bajta duljine, "WEBP"
        if (header.Length >= HeaderLength
            && header[..4].SequenceEqual("RIFF"u8)
            && header[8..12].SequenceEqual("WEBP"u8))
        {
            return ".webp";
        }
        return null;
    }
}
