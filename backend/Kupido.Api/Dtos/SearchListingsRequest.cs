using System.ComponentModel.DataAnnotations;

namespace Kupido.Api.Dtos;

public sealed class SearchListingsRequest
{
    public string? Q { get; init; }

    public string? Category { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 50)]
    public int PageSize { get; init; } = 20;
}
