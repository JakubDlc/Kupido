using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kupido.Tests.Infrastructure;

/// <summary>
/// Geschützte Endpunkte, die nur in Tests existieren (von <see cref="KupidoApiFactory"/>
/// als Application Part eingebunden). Geben die Identität bzw. die Claims des Aufrufers zurück.
/// </summary>
[ApiController]
[Route(Route)]
public sealed class WhoAmIController : ControllerBase
{
    public const string Route = "api/test/whoami";
    public const string ClaimsRoute = Route + "/claims";
    public const string JwtClaimsRoute = Route + "/claims/jwt";

    // Technische JWT-Claims, die keine Benutzeridentität beschreiben.
    private static readonly HashSet<string> TokenMetadata = ["exp", "nbf", "iat", "iss", "aud", "jti"];

    [Authorize]
    [HttpGet]
    public WhoAmIResponse Get() =>
        new(User.FindFirstValue(ClaimTypes.NameIdentifier)!, User.FindFirstValue(ClaimTypes.Email));

    /// <summary>Claims über das Standard-Schema (in Tests: Test-User).</summary>
    [Authorize]
    [HttpGet("claims")]
    public IEnumerable<ClaimResponse> GetClaims() => IdentityClaims();

    /// <summary>Claims über das echte JWT-Schema aus Program.cs.</summary>
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("claims/jwt")]
    public IEnumerable<ClaimResponse> GetJwtClaims() => IdentityClaims();

    private IEnumerable<ClaimResponse> IdentityClaims() =>
        User.Claims
            .Where(claim => !TokenMetadata.Contains(claim.Type))
            .Select(claim => new ClaimResponse(claim.Type, claim.Value))
            .OrderBy(claim => claim.Type);
}

public sealed record WhoAmIResponse(string UserId, string? Email);

public sealed record ClaimResponse(string Type, string Value);
