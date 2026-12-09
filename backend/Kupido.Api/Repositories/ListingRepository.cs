using Kupido.Api.Data;
using Kupido.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kupido.Api.Repositories;

public sealed class ListingRepository(KupidoDbContext context) : IListingRepository
{
    public Task AddAsync(Listing listing, CancellationToken cancellationToken = default)
    {
        context.Listings.Add(listing);
        return Task.CompletedTask;
    }

    public Task<Listing?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Listings.FirstOrDefaultAsync(listing => listing.Id == id, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
