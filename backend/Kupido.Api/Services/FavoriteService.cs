using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Api.Repositories;

namespace Kupido.Api.Services;

public sealed class FavoriteService(IFavoriteRepository repository) : IFavoriteService
{
    public async Task<FavoriteResult> AddAsync(Guid userId, Guid listingId, CancellationToken cancellationToken = default)
    {
        if (!await repository.ListingExistsAsync(listingId, cancellationToken))
        {
            return FavoriteResult.ListingNotFound;
        }

        await repository.AddIfMissingAsync(
            new Favorite { UserId = userId, ListingId = listingId, CreatedAt = DateTimeOffset.UtcNow },
            cancellationToken);
        return FavoriteResult.Success;
    }

    public async Task<FavoriteResult> RemoveAsync(Guid userId, Guid listingId, CancellationToken cancellationToken = default)
    {
        if (!await repository.ListingExistsAsync(listingId, cancellationToken))
        {
            return FavoriteResult.ListingNotFound;
        }

        await repository.RemoveAsync(userId, listingId, cancellationToken);
        return FavoriteResult.Success;
    }

    public async Task<PagedResult<FavoriteDto>> GetPageAsync(
        Guid userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await repository.GetPageAsync(userId, page, pageSize, cancellationToken);

        var dtos = items
            .Select(favorite => new FavoriteDto(
                favorite.ListingId,
                favorite.Listing.Title,
                favorite.Listing.Price,
                favorite.Listing.ImageUrls.FirstOrDefault(),
                favorite.CreatedAt))
            .ToList();

        return new PagedResult<FavoriteDto>(dtos, page, pageSize, totalCount);
    }
}
