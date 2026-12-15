namespace StudentPlanner.Api.Services;

/// <summary>
/// Ishod operacije bez povratne vrijednosti (npr. brisanje). Servisi ne znaju za HTTP; kontroler
/// od statusa radi odgovor (ApiControllerBase.Failure).
/// </summary>
public class ServiceResult
{
    protected ServiceResult(
        ServiceStatus status, string? detail = null, IReadOnlyDictionary<string, string[]>? errors = null)
    {
        Status = status;
        Detail = detail;
        Errors = errors ?? new Dictionary<string, string[]>();
    }

    public ServiceStatus Status { get; }

    /// <summary>Objašnjenje za 409 (engleski, D19).</summary>
    public string? Detail { get; }

    /// <summary>Greške po polju za 400 (ključ = naziv svojstva u zahtjevu).</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public bool Succeeded => Status == ServiceStatus.Ok;

    public static ServiceResult Ok() => new(ServiceStatus.Ok);

    public static ServiceResult NotFound() => new(ServiceStatus.NotFound);

    public static ServiceResult Forbidden() => new(ServiceStatus.Forbidden);

    public static ServiceResult Conflict(string detail) => new(ServiceStatus.Conflict, detail);
}
