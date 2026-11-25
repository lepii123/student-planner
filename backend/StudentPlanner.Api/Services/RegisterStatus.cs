namespace StudentPlanner.Api.Services;

/// <summary>Mogući ishodi registracije (vidi RegisterResult).</summary>
public enum RegisterStatus
{
    Success,
    EmailTaken,
    ValidationFailed,
}
