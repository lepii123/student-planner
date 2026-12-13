using System.Text.Json.Serialization;

namespace StudentPlanner.Api.Dtos.Admin;

/// <summary>
/// Tijelo PATCH /admin/users/{id}/active: true = aktivan, false = deaktiviran (ne može se prijaviti).
/// Polje je obavezno ([JsonRequired]): prazno tijelo {} je 400, a ne tiha deaktivacija.
/// </summary>
public sealed record ChangeActiveRequest([property: JsonRequired] bool IsActive);
