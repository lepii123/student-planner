using System.Globalization;
using System.Text;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Slug: oznaka za adresu napravljena od naziva ("Savjeti za učenje" → "savjeti-za-ucenje", D48).
/// Koriste ga kategorije (5.1) i obavijesti (5.2). Čiste funkcije, bez baze — servis iz baze
/// dohvati zauzete slugove i preda ih u <see cref="MakeUnique"/>.
/// </summary>
public static class SlugRules
{
    /// <summary>
    /// Mala slova, bez dijakritika (č/ć→c, š→s, ž→z, đ→dj), sve osim slova i brojki postaje crtica;
    /// višestruke crtice se spajaju, a crtice na početku i kraju brišu. Najviše maxLength znakova.
    /// Prazan rezultat (npr. naziv "!!") znači da od naziva nije moguće napraviti slug.
    /// </summary>
    public static string Slugify(string text, int maxLength)
    {
        // đ nema rastav na "d + kvačica" u Unicodeu, pa se mijenja ručno (i "dj" je uobičajeno).
        var lower = text.ToLowerInvariant().Replace("đ", "dj");

        // FormD rastavlja "č" na "c" + kvačicu (NonSpacingMark), koju zatim preskačemo.
        var builder = new StringBuilder(lower.Length);
        var pendingDash = false;
        foreach (var character in lower.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }
            if (character is (>= 'a' and <= 'z') or (>= '0' and <= '9'))
            {
                if (pendingDash && builder.Length > 0)
                {
                    builder.Append('-');
                }
                builder.Append(character);
                pendingDash = false;
            }
            else
            {
                pendingDash = true;
            }
        }
        return Truncate(builder.ToString(), maxLength);
    }

    /// <summary>
    /// Prvi slobodan slug: baseSlug, pa baseSlug-2, baseSlug-3… Kad nastavak ne stane u maxLength,
    /// skraćuje se osnova, a ne nastavak. taken = slugovi koji već postoje (usporedba bez obzira na velika slova).
    /// </summary>
    public static string MakeUnique(string baseSlug, IEnumerable<string> taken, int maxLength)
    {
        var takenSet = new HashSet<string>(taken, StringComparer.OrdinalIgnoreCase);
        if (!takenSet.Contains(baseSlug))
        {
            return baseSlug;
        }
        for (var number = 2; ; number++)
        {
            var suffix = "-" + number.ToString(CultureInfo.InvariantCulture);
            var candidate = Truncate(baseSlug, maxLength - suffix.Length) + suffix;
            if (!takenSet.Contains(candidate))
            {
                return candidate;
            }
        }
    }

    // Skraćivanje može ostaviti crticu na kraju ("rokovi-" od "rokovi-i-upisi"), pa se i ona briše.
    private static string Truncate(string slug, int maxLength) =>
        slug.Length <= maxLength ? slug : slug[..maxLength].TrimEnd('-');
}
