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

    public Task<Listing?> GetByIdWithSellerAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Listings.AsNoTracking()
            .Include(listing => listing.Seller)
            .FirstOrDefaultAsync(listing => listing.Id == id, cancellationToken);

    public async Task<(IReadOnlyList<Listing> Items, int TotalCount)> GetBySellerIdAsync(
        Guid sellerId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Listings.AsNoTracking()
            .Where(listing => listing.SellerId == sellerId)
            .OrderByDescending(listing => listing.CreatedAt);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }

    public void Remove(Listing listing) => context.Listings.Remove(listing);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
