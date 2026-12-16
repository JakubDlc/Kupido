using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Api.Repositories;

namespace Kupido.Api.Services;

public sealed class ListingService(IListingRepository repository, IUserRepository users) : IListingService
{
    public async Task<ListingSearchResponse> SearchAsync(
        SearchListingsRequest request,
        CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await repository.SearchAsync(
            request.Q,
            request.Category,
            request.Location,
            request.Condition,
            request.MinPrice,
            request.MaxPrice,
            request.Sort,
            request.Page,
            request.PageSize,
            cancellationToken);

        var totalPages = (int)(((long)totalCount + request.PageSize - 1) / request.PageSize);

        return new ListingSearchResponse(
            items.Select(ToDto).ToArray(),
            request.Page,
            request.PageSize,
            totalCount,
            totalPages);
    }

    public async Task<ListingDto> CreateAsync(
        Guid sellerId,
        CreateListingRequest request,
        CancellationToken cancellationToken = default)
    {
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            Title = request.Title!.Trim(),
            Description = request.Description!.Trim(),
            Price = request.Price!.Value,
            Category = request.Category!.Trim(),
            Location = request.Location!.Trim(),
            Condition = request.Condition!.Trim(),
            ImageUrls = request.ImageUrls?.ToList() ?? [],
            CreatedAt = DateTimeOffset.UtcNow,
            // Verkäufer kommt immer aus der Anmeldung, nie aus dem Request (REQ-INS-01).
            SellerId = sellerId
        };

        await repository.AddAsync(listing, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return ToDto(listing);
    }

    public async Task<ListingUpdateResult> UpdateAsync(
        Guid sellerId,
        Guid listingId,
        UpdateListingRequest request,
        CancellationToken cancellationToken = default)
    {
        var listing = await repository.GetByIdAsync(listingId, cancellationToken);
        if (listing is null)
        {
            return new ListingUpdateResult(ListingUpdateStatus.NotFound, null);
        }

        if (listing.SellerId != sellerId)
        {
            return new ListingUpdateResult(ListingUpdateStatus.Forbidden, null);
        }

        listing.Title = request.Title!.Trim();
        listing.Description = request.Description!.Trim();
        listing.Price = request.Price!.Value;
        listing.Category = request.Category!.Trim();
        listing.Location = request.Location!.Trim();
        listing.Condition = request.Condition!.Trim();
        listing.ImageUrls = request.ImageUrls?.ToList() ?? [];

        await repository.SaveChangesAsync(cancellationToken);

        return new ListingUpdateResult(ListingUpdateStatus.Success, ToDto(listing));
    }

    public async Task<ListingDeleteResult> DeleteAsync(
        Guid sellerId,
        Guid listingId,
        CancellationToken cancellationToken = default)
    {
        var listing = await repository.GetByIdAsync(listingId, cancellationToken);
        if (listing is null)
        {
            return new ListingDeleteResult(ListingDeleteStatus.NotFound);
        }

        if (listing.SellerId != sellerId)
        {
            return new ListingDeleteResult(ListingDeleteStatus.Forbidden);
        }

        // Konversationen verweisen mit ON DELETE RESTRICT auf das Inserat (REQ-MSG-01);
        // ohne diese Prüfung würde das Löschen am Fremdschlüssel scheitern (REQ-INS-03, #69).
        if (await repository.HasConversationsAsync(listingId, cancellationToken))
        {
            return new ListingDeleteResult(ListingDeleteStatus.HasConversations);
        }

        repository.Remove(listing);
        await repository.SaveChangesAsync(cancellationToken);

        return new ListingDeleteResult(ListingDeleteStatus.Success);
    }

    public async Task<ListingUpdateResult> MarkAsSoldAsync(
        Guid sellerId,
        Guid listingId,
        CancellationToken cancellationToken = default)
    {
        var listing = await repository.GetByIdAsync(listingId, cancellationToken);
        if (listing is null)
        {
            return new ListingUpdateResult(ListingUpdateStatus.NotFound, null);
        }

        if (listing.SellerId != sellerId)
        {
            return new ListingUpdateResult(ListingUpdateStatus.Forbidden, null);
        }

        if (!listing.IsSold)
        {
            listing.IsSold = true;
            await repository.SaveChangesAsync(cancellationToken);
        }

        return new ListingUpdateResult(ListingUpdateStatus.Success, ToDto(listing));
    }

    public async Task<PagedResult<ListingDto>?> GetMineAsync(Guid sellerId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        if (await users.FindByIdAsync(sellerId, cancellationToken) is null) return null;
        var (items, total) = await repository.GetBySellerIdAsync(sellerId, page, pageSize, cancellationToken);
        return new PagedResult<ListingDto>(items.Select(ToDto).ToList(), page, pageSize, total);
    }

    public async Task<ListingDetailDto?> GetByIdAsync(Guid listingId, CancellationToken cancellationToken = default)
    {
        var listing = await repository.GetByIdWithSellerAsync(listingId, cancellationToken);
        if (listing is null)
        {
            return null;
        }

        var favoriteCount = await repository.CountFavoritesAsync(listingId, cancellationToken);
        return ToDetailDto(listing, favoriteCount);
    }

    private static ListingDetailDto ToDetailDto(Listing listing, int favoriteCount) =>
        new(
            listing.Id,
            listing.Title,
            listing.Description,
            listing.Price,
            listing.Category,
            listing.Location,
            listing.Condition,
            listing.ImageUrls,
            listing.CreatedAt,
            listing.SellerId,
            listing.Seller?.Name ?? string.Empty,
            listing.IsSold,
            favoriteCount);

    private static ListingDto ToDto(Listing listing) =>
        new(
            listing.Id,
            listing.Title,
            listing.Description,
            listing.Price,
            listing.Category,
            listing.Location,
            listing.Condition,
            listing.ImageUrls,
            listing.CreatedAt,
            listing.SellerId,
            listing.IsSold);
}
