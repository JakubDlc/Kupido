namespace Kupido.Api.Dtos;

/// <summary>
/// Ein einzelnes Inserat mit dem Namen des Verkäufers (REQ-INS-04) und der Anzahl der Benutzer,
/// die es gemerkt haben (REQ-FAV-02, ohne Namen).
/// </summary>
public sealed record ListingDetailDto(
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
    string SellerName,
    bool IsSold,
    int FavoriteCount);
