using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace StudentPlanner.Api.Data.Converters;

/// <summary>
/// DateTime ↔ MySQL DATETIME uvijek kao UTC (odluka D27). MySQL ne pamti vremensku zonu, pa bi
/// driver vrijeme vratio kao Kind = Unspecified i JSON bi izašao bez "Z". U modelu se DateTime
/// koristi samo za trenutke (…AtUtc); lokalni datumi i vremena su DateOnly/TimeOnly (D20).
/// </summary>
public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    // U bazu: lokalno vrijeme se pretvara u UTC; "Unspecified" se smatra UTC-om.
    value => value.Kind == DateTimeKind.Local
        ? value.ToUniversalTime()
        : DateTime.SpecifyKind(value, DateTimeKind.Utc),
    // Iz baze: ista vrijednost, samo označena kao UTC.
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
