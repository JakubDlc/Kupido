using System.ComponentModel.DataAnnotations;

namespace Kupido.Api.Dtos;

public sealed class SearchListingsRequest
{
    public string? Q { get; init; }

    public string? Category { get; init; }

    public string? Location { get; init; }

    public string? Condition { get; init; }

    public decimal? MinPrice { get; init; }

    public decimal? MaxPrice { get; init; }

    [RegularExpression("^(?i:newest|price_asc|price_desc)$")]
    public string Sort { get; init; } = "newest";

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 50)]
    public int PageSize { get; init; } = 20;
}
