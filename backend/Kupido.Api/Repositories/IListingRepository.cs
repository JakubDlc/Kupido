using Kupido.Api.Entities;

namespace Kupido.Api.Repositories;

public interface IListingRepository
{
    Task AddAsync(Listing listing, CancellationToken cancellationToken = default);

    Task<Listing?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    void Remove(Listing listing);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
