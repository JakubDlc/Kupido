using Kupido.Api.Dtos;
using Kupido.Api.Extensions;
using Kupido.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kupido.Api.Controllers;

[ApiController, Authorize, Route("api/users")]
public sealed class UsersController(IUserProfileService profileService) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType<UserProfileDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<UserProfileDto>> GetMe(CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId)) return Unauthorized();
        var profile = await profileService.GetAsync(userId, cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPut("me")]
    [ProducesResponseType<UserProfileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserProfileDto>> UpdateMe(
        [FromBody] UpdateUserProfileRequest request, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length is < 2 or > 100)
        {
            ModelState.AddModelError(nameof(request.Name), "Name muss getrimmt 2 bis 100 Zeichen enthalten.");
            return ValidationProblem(ModelState);
        }
        var profile = await profileService.UpdateAsync(userId, request, cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }
}
