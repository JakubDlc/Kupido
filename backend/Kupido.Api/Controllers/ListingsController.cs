using Kupido.Api.Dtos;
using Kupido.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kupido.Api.Controllers;

[ApiController]
[Route("api/listings")]
public sealed class ListingsController(IListingService listingService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ListingDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ListingDto>> CreateListing(
        [FromBody] CreateListingRequest request,
        CancellationToken cancellationToken)
    {
        var listing = await listingService.CreateAsync(request, cancellationToken);

        return Created($"/api/listings/{listing.Id}", listing);
    }
}
