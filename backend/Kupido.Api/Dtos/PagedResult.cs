namespace Kupido.Api.Dtos;

/// <summary>Eine Seite einer Liste (<c>?page=1&amp;pageSize=20</c>), für alle Listen-Endpunkte nutzbar.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
