using System.ComponentModel.DataAnnotations;

namespace Kupido.Api.Dtos;

public sealed class CreateListingRequest
{
    [Required, MaxLength(100)]
    public string? Title { get; init; }

    [Required, MaxLength(4000)]
    public string? Description { get; init; }

    [Required, Range(0.01, 1_000_000)]
    public decimal? Price { get; init; }

    [Required, MaxLength(50)]
    public string? Category { get; init; }

    [Required, MaxLength(100)]
    public string? Location { get; init; }

    [Required, MaxLength(50)]
    public string? Condition { get; init; }

    [MaxLength(5)]
    public List<string>? ImageUrls { get; init; }
}
