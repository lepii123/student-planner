using StudentPlanner.Api.Dtos.Auth;

namespace StudentPlanner.Api.Services;

/// <summary>Ishod promjene profila (D61). Kontroler od statusa radi 200, 401 ili 409.</summary>
public sealed record ProfileUpdateResult(ProfileUpdateStatus Status, MeResponse? User = null);
