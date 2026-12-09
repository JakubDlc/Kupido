using Kupido.Api.Entities;

namespace Kupido.Api.Repositories;

public interface IListingRepository
{
    Task AddAsync(Listing listing, CancellationToken cancellationToken = default);

    Task<Listing?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Listing> Items, int TotalCount)> GetBySellerIdAsync(
        Guid sellerId, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<bool> HasConversationsAsync(Guid listingId, CancellationToken cancellationToken = default);

    void Remove(Listing listing);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
