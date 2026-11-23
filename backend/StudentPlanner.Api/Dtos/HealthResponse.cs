namespace StudentPlanner.Api.Dtos;

/// <summary>Odgovor endpointa GET /api/v1/health kad je sve ispravno.</summary>
public sealed record HealthResponse(string Status, string Database);
