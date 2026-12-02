using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kupido.Tests.Infrastructure;

/// <summary>
/// Geschützter Endpunkt, der nur in Tests existiert (wird von <see cref="KupidoApiFactory"/>
/// als Application Part eingebunden). Gibt die Identität des Aufrufers zurück.
/// </summary>
[ApiController]
[Authorize]
[Route(Route)]
public sealed class WhoAmIController : ControllerBase
{
    public const string Route = "api/test/whoami";

    [HttpGet]
    public WhoAmIResponse Get() =>
        new(User.FindFirstValue(ClaimTypes.NameIdentifier)!, User.Identity?.Name);
}

public sealed record WhoAmIResponse(string UserId, string? UserName);
