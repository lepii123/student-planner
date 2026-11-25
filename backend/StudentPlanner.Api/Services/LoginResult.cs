using StudentPlanner.Api.Dtos.Auth;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Ishod prijave. Kontroler od statusa radi 200, 401 ili 429.
/// RetryAfter: samo za LockedOut — koliko još traje zaključavanje (header Retry-After).
/// </summary>
public sealed record LoginResult(LoginStatus Status, MeResponse? User = null, TimeSpan? RetryAfter = null);
