using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Dtos.Courses;

/// <summary>
/// Tijelo PUT /courses/{id}/grade (7.7, D47): konačna ocjena 1–5, ili null = još nije ocijenjeno
/// (briše ocjenu). Ocjena izvan 1–5 → 400 uz FinalGrade. Polje je obavezno ([JsonRequired]):
/// prazno tijelo <c>{}</c> je 400, a ne tiho brisanje ocjene — za brisanje se šalje izričito null.
/// Range ostaje na parametru (MVC validira parametre konstruktora recorda), JsonRequired ide na
/// svojstvo jer ga čita System.Text.Json.
/// </summary>
public sealed record SaveGradeRequest([property: JsonRequired][Range(1, 5)] int? FinalGrade);
