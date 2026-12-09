using Kupido.Api.Entities;

namespace Kupido.Api.Repositories;

public interface IListingRepository
{
    Task<(IReadOnlyList<Listing> Items, int TotalCount)> SearchAsync(
        string? searchTerm,
        string? category,
        string? location,
        string? condition,
        decimal? minPrice,
        decimal? maxPrice,
        string sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(Listing listing, CancellationToken cancellationToken = default);

    Task<Listing?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Lädt ein Inserat samt Verkäufer für die öffentliche Detailansicht (REQ-INS-04).</summary>
    Task<Listing?> GetByIdWithSellerAsync(Guid id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Listing> Items, int TotalCount)> GetBySellerIdAsync(
        Guid sellerId, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<bool> HasConversationsAsync(Guid listingId, CancellationToken cancellationToken = default);

    void Remove(Listing listing);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
