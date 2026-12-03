namespace Kupido.Api.Dtos;

/// <summary>Eintrag der Merkliste (REQ-FAV-01). <see cref="ThumbnailUrl"/> ist das erste Bild des Inserats.</summary>
public sealed record FavoriteDto(
    Guid ListingId,
    string Title,
    decimal Price,
    string? ThumbnailUrl,
    DateTimeOffset FavoritedAt);
