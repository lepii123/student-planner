namespace StudentPlanner.Api.Services;

/// <summary>Mogući ishodi prijave (vidi LoginResult).</summary>
public enum LoginStatus
{
    Success,
    InvalidCredentials,
    LockedOut,
}
