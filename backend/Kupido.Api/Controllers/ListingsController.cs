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
    /// <summary>Liefert ein einzelnes Inserat mit Verkäufername; ohne Anmeldung aufrufbar (REQ-INS-04).</summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType<ListingDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ListingDetailDto>> GetListing(Guid id, CancellationToken cancellationToken)
    {
        var listing = await listingService.GetByIdAsync(id, cancellationToken);
        return listing is null ? NotFoundProblem(id) : Ok(listing);
    }

    [HttpGet]
    [ProducesResponseType<ListingSearchResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ListingSearchResponse>> SearchListings(
        [FromQuery] SearchListingsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await listingService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("mine")]
    [Authorize]
    [ProducesResponseType<PagedResult<ListingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ListingDto>>> GetMine(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        if (!User.TryGetUserId(out var userId)) return Unauthorized();
        if (page < 1 || pageSize is < 1 or > 100)
            return ValidationProblem("page must be >= 1 and pageSize must be between 1 and 100.");
        var result = await listingService.GetMineAsync(userId, page, pageSize, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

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

    /// <summary>Ersetzt ein eigenes Inserat vollständig (REQ-INS-02).</summary>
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
            ListingUpdateStatus.Forbidden => ForbiddenProblem(id),
            _ => NotFoundProblem(id)
        };
    }

    /// <summary>
    /// Löscht ein eigenes Inserat; es ist danach über keine Abfrage mehr auffindbar (REQ-INS-03).
    /// Hat das Inserat Konversationen, bleibt es erhalten und die API antwortet mit 409.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteListing(Guid id, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await listingService.DeleteAsync(userId, id, cancellationToken);

        return result.Status switch
        {
            ListingDeleteStatus.Success => NoContent(),
            ListingDeleteStatus.Forbidden => ForbiddenProblem(id),
            ListingDeleteStatus.HasConversations => ConflictProblem(id),
            _ => NotFoundProblem(id)
        };
    }

    /// <summary>Lädt ein Bild zum eigenen Inserat hoch (REQ-INS-05).</summary>
    [HttpPost("{id:guid}/images")]
    [Authorize]
    [ProducesResponseType<ListingDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ListingDto>> UploadListingImage(
        Guid id,
        [FromForm] IFormFile file,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        await using var stream = file.OpenReadStream();
        var result = await listingService.UploadImageAsync(userId, id, file.Length, stream, cancellationToken);

        return result.Status switch
        {
            ListingImageUploadStatus.Success => Created($"/api/listings/{id}", result.Listing),
            ListingImageUploadStatus.Forbidden => ForbiddenProblem(id),
            ListingImageUploadStatus.NotFound => NotFoundProblem(id),
            _ => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Ungültiges Bild.",
                detail: result.Detail)
        };
    }

    /// <summary>Entfernt ein hochgeladenes Bild vom eigenen Inserat (REQ-INS-05).</summary>
    [HttpDelete("{id:guid}/images/{imageId:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteListingImage(Guid id, Guid imageId, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await listingService.DeleteImageAsync(userId, id, imageId, cancellationToken);

        return result.Status switch
        {
            ListingImageDeleteStatus.Success => NoContent(),
            ListingImageDeleteStatus.Forbidden => ForbiddenProblem(id),
            ListingImageDeleteStatus.NotFound => NotFoundProblem(id),
            _ => ImageNotFoundProblem(id, imageId)
        };
    }

    /// <summary>Markiert ein eigenes Inserat als verkauft (REQ-INS-03).</summary>
    [HttpPost("{id:guid}/sold")]
    [Authorize]
    [ProducesResponseType<ListingDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ListingDto>> MarkListingAsSold(Guid id, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await listingService.MarkAsSoldAsync(userId, id, cancellationToken);

        return result.Status switch
        {
            ListingUpdateStatus.Success => Ok(result.Listing),
            ListingUpdateStatus.Forbidden => ForbiddenProblem(id),
            _ => NotFoundProblem(id)
        };
    }

    private ObjectResult ForbiddenProblem(Guid listingId) =>
        Problem(
            statusCode: StatusCodes.Status403Forbidden,
            title: "Inserat gehört einem anderen Benutzer.",
            detail: $"Das Inserat {listingId} kann nur von seinem Besitzer bearbeitet werden.");

    private ObjectResult ConflictProblem(Guid listingId) =>
        Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Inserat hat Konversationen.",
            detail: $"Das Inserat {listingId} kann nicht gelöscht werden, weil dazu Konversationen mit Nachrichten existieren. Markiere es stattdessen als verkauft.");

    private ObjectResult NotFoundProblem(Guid listingId) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Inserat nicht gefunden.",
            detail: $"Das Inserat {listingId} existiert nicht.");

    private ObjectResult ImageNotFoundProblem(Guid listingId, Guid imageId) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Bild nicht gefunden.",
            detail: $"Das Bild {imageId} am Inserat {listingId} existiert nicht.");
}
