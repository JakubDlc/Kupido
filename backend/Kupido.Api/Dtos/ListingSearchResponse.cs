namespace Kupido.Api.Dtos;

public sealed record ListingSearchResponse(
    IReadOnlyList<ListingDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
