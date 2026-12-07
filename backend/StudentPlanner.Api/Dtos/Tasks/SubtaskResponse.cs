namespace StudentPlanner.Api.Dtos.Tasks;

/// <summary>Podzadatak u odgovorima API-ja.</summary>
public sealed record SubtaskResponse(int Id, int TaskId, string Title, bool IsDone, int Order);
