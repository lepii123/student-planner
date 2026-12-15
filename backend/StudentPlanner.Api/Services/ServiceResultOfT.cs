namespace StudentPlanner.Api.Services;

/// <summary>Ishod operacije koja pri uspjehu vraća vrijednost (npr. SemesterResponse).</summary>
public sealed class ServiceResult<T> : ServiceResult
{
    private ServiceResult(
        ServiceStatus status, T? value = default, string? detail = null,
        IReadOnlyDictionary<string, string[]>? errors = null)
        : base(status, detail, errors)
    {
        Value = value;
    }

    /// <summary>Postoji samo kad je Succeeded.</summary>
    public T? Value { get; }

    public static ServiceResult<T> Ok(T value) => new(ServiceStatus.Ok, value);

    // "new" skriva istoimenu metodu bazne klase ServiceResult: ova vraća ServiceResult<T>, pa servis
    // može napisati "return ServiceResult<SemesterResponse>.NotFound();". (C# nema "static override";
    // statičke metode se ne nadjačavaju nego skrivaju.)
    public static new ServiceResult<T> NotFound() => new(ServiceStatus.NotFound);

    public static new ServiceResult<T> Forbidden() => new(ServiceStatus.Forbidden);

    public static new ServiceResult<T> Conflict(string detail) => new(ServiceStatus.Conflict, detail: detail);

    /// <summary>400 s jednom porukom uz polje (field = naziv svojstva u zahtjevu, npr. "EndDate").</summary>
    public static ServiceResult<T> Invalid(string field, string message) =>
        new(ServiceStatus.ValidationFailed, errors: new Dictionary<string, string[]> { [field] = [message] });

    /// <summary>400 s porukama uz više polja odjednom (korisnik odmah vidi sve greške).</summary>
    public static ServiceResult<T> Invalid(IReadOnlyDictionary<string, string[]> errors) =>
        new(ServiceStatus.ValidationFailed, errors: errors);
}
