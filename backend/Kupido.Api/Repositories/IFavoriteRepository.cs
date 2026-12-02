using Kupido.Api.Entities;

namespace Kupido.Api.Repositories;

public interface IFavoriteRepository
{
    Task<bool> ListingExistsAsync(Guid listingId, CancellationToken cancellationToken);

    /// <summary>Speichert den Favoriten, falls es ihn noch nicht gibt (auch bei gleichzeitigen Anfragen).</summary>
    Task AddIfMissingAsync(Favorite favorite, CancellationToken cancellationToken);

    Task RemoveAsync(Guid userId, Guid listingId, CancellationToken cancellationToken);

    /// <summary>Favoriten des Benutzers mit Inserat, neueste zuerst.</summary>
    Task<(IReadOnlyList<Favorite> Items, int TotalCount)> GetPageAsync(
        Guid userId, int page, int pageSize, CancellationToken cancellationToken);
}
