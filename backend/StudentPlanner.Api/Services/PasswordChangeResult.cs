namespace StudentPlanner.Api.Services;

/// <summary>
/// Ishod promjene lozinke (D65). Kontroler od statusa radi 204, 400 (Errors po polju), 401 ili 409.
/// Errors: "CurrentPassword" ili "NewPassword" → poruke, isti oblik kao greške iz atributa.
/// </summary>
public sealed record PasswordChangeResult(
    PasswordChangeStatus Status,
    IReadOnlyDictionary<string, string[]>? Errors = null);

public enum PasswordChangeStatus
{
    Changed,
    ValidationFailed,
    UserNotFound,
    Conflict,
}
