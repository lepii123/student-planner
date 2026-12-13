using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Api.Dtos.Admin;

/// <summary>Upit GET /admin/users (PLAN 9.2, D54): pretraga po e-mailu ili imenu i straničenje.</summary>
public sealed class AdminUserFilter
{
    /// <summary>Dio e-maila ili imena, bez razlike velikih i malih slova; prazno = svi.</summary>
    [StringLength(100)]
    public string? Search { get; init; }

    /// <summary>Najviše 1000, kao drugdje: granica čuva izračun pomaka od prekoračenja int-a.</summary>
    [Range(1, 1000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}
