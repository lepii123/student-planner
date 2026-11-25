using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Data.Configurations;

/// <summary>
/// Tri uloge (PLAN 10.2) upisuju se kroz migraciju (HasData), ne pri pokretanju aplikacije:
/// svaka baza nakon "database update" ima uloge, a pokretanje ne ovisi o dostupnosti baze.
/// Id i ConcurrencyStamp su fiksni, inače bi svaka nova migracija "mijenjala" ove retke.
/// </summary>
public sealed class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            CreateRole("88644a5e-6e4b-48f8-b898-375083dc6486", Roles.Student),
            CreateRole("0119bfe1-22fa-45c2-878a-1220eef70306", Roles.Editor),
            CreateRole("26e89780-a552-4e40-add2-04bfc665ed84", Roles.Admin));
    }

    private static IdentityRole CreateRole(string id, string name) => new()
    {
        Id = id,
        Name = name,
        NormalizedName = name.ToUpperInvariant(),
        ConcurrencyStamp = id,
    };
}
