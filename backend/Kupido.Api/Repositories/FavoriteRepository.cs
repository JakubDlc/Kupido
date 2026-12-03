using Kupido.Api.Data;
using Kupido.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Kupido.Api.Repositories;

public sealed class FavoriteRepository(KupidoDbContext context) : IFavoriteRepository
{
    public Task<bool> ListingExistsAsync(Guid listingId, CancellationToken cancellationToken) =>
        context.Listings.AnyAsync(listing => listing.Id == listingId, cancellationToken);

    public async Task AddIfMissingAsync(Favorite favorite, CancellationToken cancellationToken)
    {
        var exists = await context.Favorites.AnyAsync(
            f => f.UserId == favorite.UserId && f.ListingId == favorite.ListingId, cancellationToken);
        if (exists)
        {
            return;
        }

        context.Favorites.Add(favorite);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Gleichzeitige Anfrage hat denselben Favoriten schon gespeichert → Ziel erreicht.
            context.Entry(favorite).State = EntityState.Detached;
        }
    }

    public Task RemoveAsync(Guid userId, Guid listingId, CancellationToken cancellationToken) =>
        context.Favorites
            .Where(f => f.UserId == userId && f.ListingId == listingId)
            .ExecuteDeleteAsync(cancellationToken);

    public async Task<(IReadOnlyList<Favorite> Items, int TotalCount)> GetPageAsync(
        Guid userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var own = context.Favorites.AsNoTracking().Where(f => f.UserId == userId);

        var totalCount = await own.CountAsync(cancellationToken);
        var items = await own
            .Include(f => f.Listing)
            .OrderByDescending(f => f.CreatedAt)
            .ThenBy(f => f.ListingId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
