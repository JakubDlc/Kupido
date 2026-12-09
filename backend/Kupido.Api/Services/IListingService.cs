using Kupido.Api.Dtos;

namespace Kupido.Api.Services;

public interface IListingService
{
    Task<ListingDto> CreateAsync(Guid sellerId, CreateListingRequest request, CancellationToken cancellationToken = default);
}
