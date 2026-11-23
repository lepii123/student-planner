using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace StudentPlanner.Api.Data.Converters;

/// <summary>
/// TimeOnly ↔ TimeSpan za MySQL TIME stupac. Oracleov driver (MySql.Data) TIME čita kao TimeSpan
/// i ne zna ga sam pretvoriti u TimeOnly, pa pretvorbu radi EF na granici s driverom.
/// </summary>
public sealed class TimeOnlyConverter() : ValueConverter<TimeOnly, TimeSpan>(
    time => time.ToTimeSpan(),
    timeSpan => TimeOnly.FromTimeSpan(timeSpan));
