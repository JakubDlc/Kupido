using Kupido.Api.Data;
using Kupido.Api.Entities;

namespace Kupido.Api.Repositories;

public sealed class ListingRepository(KupidoDbContext context) : IListingRepository
{
    public Task AddAsync(Listing listing, CancellationToken cancellationToken = default)
    {
        context.Listings.Add(listing);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
