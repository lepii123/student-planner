namespace StudentPlanner.Api.Dtos.Dashboard;

/// <summary>Napredak danas (7.3): od zadataka s rokom danas (bez otkazanih) koliko je završeno.</summary>
public sealed record TodayProgressResponse(int Completed, int Total);
