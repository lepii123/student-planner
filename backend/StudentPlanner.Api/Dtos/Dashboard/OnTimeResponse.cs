namespace StudentPlanner.Api.Dtos.Dashboard;

/// <summary>
/// Predano na vrijeme (7.3): od zadataka s rokom završenih u zadnjih 30 dana koliko ih je završeno
/// do roka. Percent je cijeli broj, null kad nema nijednog („Još nema podataka“).
/// </summary>
public sealed record OnTimeResponse(int Completed, int OnTime, int? Percent);
