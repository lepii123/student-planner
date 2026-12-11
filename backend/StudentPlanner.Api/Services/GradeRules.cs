namespace StudentPlanner.Api.Services;

/// <summary>Pravila ocjena (PLAN 7.7) kao čiste funkcije, da se mogu unit testirati.</summary>
public static class GradeRules
{
    /// <summary>Položen = konačna ocjena 2–5 (1 je nedovoljan, null još nije ocijenjen).</summary>
    public static bool IsPassed(int? finalGrade) => finalGrade is >= 2 and <= 5;

    /// <summary>
    /// Težinski prosjek = Σ(ocjena × ECTS) / Σ(ECTS), samo položeni kolegiji, na dvije decimale
    /// (pola prema gore: 4,125 → 4,13). Null kad nema nijednog položenog.
    /// </summary>
    public static decimal? WeightedAverage(IEnumerable<(int? FinalGrade, int Ects)> courses)
    {
        var passed = courses.Where(c => IsPassed(c.FinalGrade)).ToList();
        var ects = passed.Sum(c => c.Ects);
        if (ects == 0)
        {
            return null;
        }
        // decimal računa bez binarnih grešaka (double bi 4,125 mogao spremiti kao 4,12499…).
        decimal weighted = passed.Sum(c => c.FinalGrade!.Value * c.Ects);
        return Math.Round(weighted / ects, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Ostvareni ECTS = zbroj ECTS-a položenih kolegija.</summary>
    public static int EarnedEcts(IEnumerable<(int? FinalGrade, int Ects)> courses) =>
        courses.Where(c => IsPassed(c.FinalGrade)).Sum(c => c.Ects);
}
