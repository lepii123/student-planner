namespace StudentPlanner.Api.Integrations.GoogleCalendar;

/// <summary>Što je stiglo u callback: parametri od Googlea i kolačić sa state-om.</summary>
public sealed record GoogleCallback(string? Code, string? State, string? Error, string? StateCookie);
