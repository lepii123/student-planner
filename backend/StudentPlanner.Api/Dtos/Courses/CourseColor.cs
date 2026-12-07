namespace StudentPlanner.Api.Dtos.Courses;

/// <summary>
/// Boja kolegija je bilo koja boja u obliku "#RRGGBB". Frontend nudi paletu, ali API prihvaća
/// svaku ispravnu boju (paleta je stvar sučelja, ne pravilo podataka).
/// </summary>
public static class CourseColor
{
    public const string Pattern = "^#[0-9A-Fa-f]{6}$";

    public const string ErrorMessage = "Color must be in the format #RRGGBB.";
}
