using Kupido.Api.Dtos;
using Kupido.Api.Extensions;
using Kupido.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kupido.Api.Controllers;

[ApiController]
[Route("api/listings")]
public sealed class ListingsController(IListingService listingService) : ControllerBase
{
    /// <summary>Legt ein Inserat für den eingeloggten Benutzer als Verkäufer an (REQ-INS-01).</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType<ListingDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ListingDto>> CreateListing(
        [FromBody] CreateListingRequest request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var sellerId))
        {
            return Unauthorized();
        }

        var listing = await listingService.CreateAsync(sellerId, request, cancellationToken);

        return Created($"/api/listings/{listing.Id}", listing);
    }
}
