using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Api.Repositories;

namespace Kupido.Api.Services;

public sealed class ListingService(IListingRepository repository, IUserRepository users, IImageStorage images) : IListingService
{
    public const int MaxImages = 5;
    public const long MaxImageBytes = 5 * 1024 * 1024;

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

        var imageUrls = listing.ImageUrls.ToList();
        repository.Remove(listing);
        await repository.SaveChangesAsync(cancellationToken);
        // Erst nach erfolgreichem Löschen des Inserats die verwalteten Bilddateien entfernen (REQ-INS-05).
        foreach (var imageUrl in imageUrls)
        {
            images.DeleteByUrl(imageUrl);
        }

        return new ListingDeleteResult(ListingDeleteStatus.Success);
    }

    public async Task<ListingImageUploadResult> UploadImageAsync(
        Guid sellerId,
        Guid listingId,
        long length,
        Stream content,
        CancellationToken cancellationToken = default)
    {
        var listing = await repository.GetByIdAsync(listingId, cancellationToken);
        if (listing is null)
        {
            return new ListingImageUploadResult(ListingImageUploadStatus.NotFound, null);
        }

        if (listing.SellerId != sellerId)
        {
            return new ListingImageUploadResult(ListingImageUploadStatus.Forbidden, null);
        }

        if (listing.ImageUrls.Count >= MaxImages)
        {
            return new ListingImageUploadResult(
                ListingImageUploadStatus.TooManyImages,
                null,
                $"Ein Inserat darf höchstens {MaxImages} Bilder haben.");
        }

        if (length <= 0)
        {
            return new ListingImageUploadResult(
                ListingImageUploadStatus.InvalidType,
                null,
                "Die Datei ist leer.");
        }

        if (length > MaxImageBytes)
        {
            return new ListingImageUploadResult(
                ListingImageUploadStatus.TooLarge,
                null,
                "Ein Bild darf höchstens 5 MB groß sein.");
        }

        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        if (buffer.Length > MaxImageBytes)
        {
            return new ListingImageUploadResult(
                ListingImageUploadStatus.TooLarge,
                null,
                "Ein Bild darf höchstens 5 MB groß sein.");
        }

        var bytes = buffer.ToArray();
        var imageType = ImageContentInspector.Detect(bytes);
        if (imageType is null)
        {
            return new ListingImageUploadResult(
                ListingImageUploadStatus.InvalidType,
                null,
                "Erlaubt sind nur JPG, PNG und WebP.");
        }

        var imageUrl = await images.SaveAsync(Guid.NewGuid(), imageType.Value, bytes, cancellationToken);
        listing.ImageUrls = [.. listing.ImageUrls, imageUrl];
        try
        {
            await repository.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            images.DeleteByUrl(imageUrl);
            throw;
        }

        return new ListingImageUploadResult(ListingImageUploadStatus.Success, ToDto(listing));
    }

    public async Task<ListingImageDeleteResult> DeleteImageAsync(
        Guid sellerId,
        Guid listingId,
        Guid imageId,
        CancellationToken cancellationToken = default)
    {
        var listing = await repository.GetByIdAsync(listingId, cancellationToken);
        if (listing is null)
        {
            return new ListingImageDeleteResult(ListingImageDeleteStatus.NotFound);
        }

        if (listing.SellerId != sellerId)
        {
            return new ListingImageDeleteResult(ListingImageDeleteStatus.Forbidden);
        }

        var urlPrefix = $"{ListingImageUrls.BasePath}/{imageId:N}.";
        var imageUrl = listing.ImageUrls.FirstOrDefault(
            url => url.StartsWith(urlPrefix, StringComparison.Ordinal));
        if (imageUrl is null)
        {
            return new ListingImageDeleteResult(ListingImageDeleteStatus.ImageNotFound);
        }

        listing.ImageUrls = listing.ImageUrls.Where(url => url != imageUrl).ToList();
        await repository.SaveChangesAsync(cancellationToken);
        images.DeleteByUrl(imageUrl);

        return new ListingImageDeleteResult(ListingImageDeleteStatus.Success);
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
