using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Api.Repositories;

namespace Kupido.Api.Services;

public sealed class ListingService(IListingRepository repository) : IListingService
{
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

        return new ListingDto(
            listing.Id,
            listing.Title,
            listing.Description,
            listing.Price,
            listing.Category,
            listing.Location,
            listing.Condition,
            listing.ImageUrls,
            listing.CreatedAt,
            listing.SellerId);
    }
}
