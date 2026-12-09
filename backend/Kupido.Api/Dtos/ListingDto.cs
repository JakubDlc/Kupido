namespace Kupido.Api.Dtos;

public sealed record ListingDto(
    Guid Id,
    string Title,
    string Description,
    decimal Price,
    string Category,
    string Location,
    string Condition,
    IReadOnlyList<string> ImageUrls,
    DateTimeOffset CreatedAt,
    Guid SellerId,
    bool IsSold);
