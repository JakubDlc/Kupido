using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Kupido.Api.DTOs;
using Kupido.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kupido.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthenticationService authentication) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthUserDto>> Register(AuthCredentialsDto credentials, CancellationToken cancellationToken)
    {
        try
        {
            var user = await authentication.RegisterAsync(credentials, cancellationToken);
            return Created(string.Empty, user);
        }
        catch (DuplicateEmailException)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Registrierung nicht möglich.", detail: "Diese E-Mail-Adresse wird bereits verwendet.");
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(AuthCredentialsDto credentials, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await authentication.LoginAsync(credentials, cancellationToken));
        }
        catch (InvalidCredentialsException)
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Anmeldung fehlgeschlagen.", detail: "E-Mail-Adresse oder Passwort ist ungültig.");
        }
        catch (MissingJwtKeyException)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "Authentifizierung ist nicht konfiguriert.");
        }
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<AuthUserDto>> GetCurrentUser(CancellationToken cancellationToken)
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(subject, out var userId))
        {
            return Unauthorized();
        }

        var user = await authentication.GetUserAsync(userId, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }
}
