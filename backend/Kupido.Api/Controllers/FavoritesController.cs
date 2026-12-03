using System.ComponentModel.DataAnnotations;
using Kupido.Api.Dtos;
using Kupido.Api.Extensions;
using Kupido.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kupido.Api.Controllers;

/// <summary>Merkliste des angemeldeten Benutzers (REQ-FAV-01).</summary>
[ApiController]
[Authorize]
[Route("api/favorites")]
public sealed class FavoritesController(IFavoriteService favorites) : ControllerBase
{
    public const int MaxPageSize = 100;

    [HttpPut("{listingId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Add(Guid listingId, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await favorites.AddAsync(userId, listingId, cancellationToken);
        return result == FavoriteResult.Success ? NoContent() : ListingNotFound(listingId);
    }

    [HttpDelete("{listingId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(Guid listingId, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await favorites.RemoveAsync(userId, listingId, cancellationToken);
        return result == FavoriteResult.Success ? NoContent() : ListingNotFound(listingId);
    }

    [HttpGet]
    [ProducesResponseType<PagedResult<FavoriteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<FavoriteDto>>> GetPage(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, MaxPageSize)] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return Ok(await favorites.GetPageAsync(userId, page, pageSize, cancellationToken));
    }

    private ObjectResult ListingNotFound(Guid listingId) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Inserat nicht gefunden.",
            detail: $"Das Inserat {listingId} existiert nicht.");
}
