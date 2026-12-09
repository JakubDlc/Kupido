using Kupido.Api.Dtos;

namespace Kupido.Api.Services;

public interface IListingService
{
    Task<ListingSearchResponse> SearchAsync(
        SearchListingsRequest request,
        CancellationToken cancellationToken = default);

    Task<ListingDto> CreateAsync(Guid sellerId, CreateListingRequest request, CancellationToken cancellationToken = default);

    Task<ListingUpdateResult> UpdateAsync(
        Guid sellerId,
        Guid listingId,
        UpdateListingRequest request,
        CancellationToken cancellationToken = default);

    Task<ListingDeleteResult> DeleteAsync(
        Guid sellerId,
        Guid listingId,
        CancellationToken cancellationToken = default);

    Task<ListingUpdateResult> MarkAsSoldAsync(
        Guid sellerId,
        Guid listingId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ListingDto>?> GetMineAsync(Guid sellerId, int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Ein einzelnes Inserat mit Verkäufername, oder null wenn es nicht existiert (REQ-INS-04).</summary>
    Task<ListingDetailDto?> GetByIdAsync(Guid listingId, CancellationToken cancellationToken = default);
}
