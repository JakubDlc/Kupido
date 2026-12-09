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

    [HttpPut("{id:guid}")]
    [Authorize]
    [ProducesResponseType<ListingDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ListingDto>> UpdateListing(
        Guid id,
        [FromBody] UpdateListingRequest request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await listingService.UpdateAsync(userId, id, request, cancellationToken);

        return result.Status switch
        {
            ListingUpdateStatus.Success => Ok(result.Listing),
            ListingUpdateStatus.Forbidden => Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Inserat gehört einem anderen Benutzer.",
                detail: $"Das Inserat {id} kann nur von seinem Besitzer bearbeitet werden."),
            _ => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Inserat nicht gefunden.",
                detail: $"Das Inserat {id} existiert nicht.")
        };
    }
}
