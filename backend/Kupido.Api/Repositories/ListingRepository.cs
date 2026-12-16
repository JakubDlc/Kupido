using Kupido.Api.Data;
using Kupido.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kupido.Api.Repositories;

public sealed class ListingRepository(KupidoDbContext context) : IListingRepository
{
    public async Task<(IReadOnlyList<Listing> Items, int TotalCount)> SearchAsync(
        string? searchTerm,
        string? category,
        string? location,
        string? condition,
        decimal? minPrice,
        decimal? maxPrice,
        string sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Listing> listings = context.Listings.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var pattern = $"%{EscapeLikePattern(searchTerm.Trim())}%";
            listings = listings.Where(listing =>
                EF.Functions.ILike(listing.Title, pattern, "\\")
                || EF.Functions.ILike(listing.Description, pattern, "\\"));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var exactCategory = EscapeLikePattern(category.Trim());
            listings = listings.Where(listing =>
                EF.Functions.ILike(listing.Category, exactCategory, "\\"));
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            var pattern = $"%{EscapeLikePattern(location.Trim())}%";
            listings = listings.Where(listing =>
                EF.Functions.ILike(listing.Location, pattern, "\\"));
        }

        if (!string.IsNullOrWhiteSpace(condition))
        {
            var exactCondition = EscapeLikePattern(condition.Trim());
            listings = listings.Where(listing =>
                EF.Functions.ILike(listing.Condition, exactCondition, "\\"));
        }

        if (minPrice.HasValue)
        {
            listings = listings.Where(listing => listing.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            listings = listings.Where(listing => listing.Price <= maxPrice.Value);
        }

        var totalCount = await listings.CountAsync(cancellationToken);
        var skip = (int)Math.Min(((long)page - 1) * pageSize, int.MaxValue);
        var orderedListings = sort.ToLowerInvariant() switch
        {
            "newest" => listings
                .OrderByDescending(listing => listing.CreatedAt)
                .ThenBy(listing => listing.Id),
            "price_asc" => listings
                .OrderBy(listing => listing.Price)
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenBy(listing => listing.Id),
            "price_desc" => listings
                .OrderByDescending(listing => listing.Price)
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenBy(listing => listing.Id),
            _ => throw new ArgumentOutOfRangeException(nameof(sort), sort, "Unsupported listing sort value.")
        };
        var items = await orderedListings
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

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

    public Task<int> CountFavoritesAsync(Guid listingId, CancellationToken cancellationToken = default) =>
        context.Favorites.CountAsync(favorite => favorite.ListingId == listingId, cancellationToken);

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

    public Task<bool> HasConversationsAsync(Guid listingId, CancellationToken cancellationToken = default) =>
        context.Conversations.AsNoTracking()
            .AnyAsync(conversation => conversation.ListingId == listingId, cancellationToken);

    public void Remove(Listing listing) => context.Listings.Remove(listing);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);

    private static string EscapeLikePattern(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
