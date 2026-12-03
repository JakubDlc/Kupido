using Kupido.Api.Dtos;

namespace Kupido.Api.Services;

public enum FavoriteResult
{
    Success,
    ListingNotFound,
}

public interface IFavoriteService
{
    /// <summary>Merkt das Inserat für den Benutzer. Idempotent: doppeltes Merken ist erfolgreich.</summary>
    Task<FavoriteResult> AddAsync(Guid userId, Guid listingId, CancellationToken cancellationToken = default);

    /// <summary>Entfernt das Inserat aus den Favoriten des Benutzers. Idempotent, solange das Inserat existiert.</summary>
    Task<FavoriteResult> RemoveAsync(Guid userId, Guid listingId, CancellationToken cancellationToken = default);

    Task<PagedResult<FavoriteDto>> GetPageAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken = default);
}
