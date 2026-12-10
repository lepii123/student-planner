namespace StudentPlanner.Api.Dtos.Dashboard;

/// <summary>Jedan dan tekućeg tjedna (pon–ned): broj zadataka završenih tog lokalnog dana (7.3).</summary>
public sealed record WeekDayResponse(DateOnly Date, int Completed);
