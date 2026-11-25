using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// API koji kolačić provjerava pri svakom zahtjevu (ValidationInterval = 0) umjesto svake minute,
/// da test deaktivacije / promjene uloge ne mora čekati minutu. Da je u aplikaciji interval
/// zaista 1 minuta, provjerava zaseban test na glavnom API-ju.
/// </summary>
public sealed class ImmediateSessionCheckFactory : ApiFactoryBase
{
    protected override void ConfigureServices(IServiceCollection services) =>
        services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);
}
