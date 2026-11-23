using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace StudentPlanner.Api.Data.Converters;

/// <summary>
/// DateOnly ↔ DateTime za MySQL DATE stupac. Oracleov driver (MySql.Data) DATE čita kao DateTime
/// i ne zna ga sam pretvoriti u DateOnly, pa pretvorbu radi EF na granici s driverom.
/// </summary>
public sealed class DateOnlyConverter() : ValueConverter<DateOnly, DateTime>(
    date => date.ToDateTime(TimeOnly.MinValue),
    dateTime => DateOnly.FromDateTime(dateTime));
