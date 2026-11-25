using StudentPlanner.Api.Dtos.Auth;

namespace StudentPlanner.Api.Services;

/// <summary>
/// Ishod registracije. Servis ne zna za HTTP; kontroler od statusa radi 201, 409 ili 400.
/// Errors: naziv polja ("Email", "Password") → poruke, isti oblik kao greške iz atributa.
/// </summary>
public sealed record RegisterResult(
    RegisterStatus Status,
    MeResponse? User = null,
    IReadOnlyDictionary<string, string[]>? Errors = null);
