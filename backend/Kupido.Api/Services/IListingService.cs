using Kupido.Api.Dtos;

namespace Kupido.Api.Services;

public interface IListingService
{
    Task<ListingDto> CreateAsync(CreateListingRequest request, CancellationToken cancellationToken = default);
}
