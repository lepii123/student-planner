namespace StudentPlanner.Api.Dtos;

/// <summary>Stranica popisa (PLAN 9.1): { items, page, pageSize, totalCount }.</summary>
public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
