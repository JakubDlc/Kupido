using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Kupido.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Liest die User-Id des angemeldeten Benutzers. JwtBearer bildet <c>sub</c> auf
    /// <see cref="ClaimTypes.NameIdentifier"/> ab; <c>sub</c> wird zusätzlich akzeptiert.
    /// </summary>
    public static bool TryGetUserId(this ClaimsPrincipal user, out Guid userId) =>
        Guid.TryParse(
            user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub),
            out userId);
}
