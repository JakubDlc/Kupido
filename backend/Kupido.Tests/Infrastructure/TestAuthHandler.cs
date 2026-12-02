using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kupido.Tests.Infrastructure;

/// <summary>
/// Authentifizierung nur für Tests: liest den Benutzer aus den X-Test-User-Headern,
/// die <see cref="TestUserFactoryExtensions.CreateClientAsUser"/> setzt.
/// Ohne Header kein Benutzer → geschützte Endpunkte antworten mit 401.
/// Existiert nur im Testprojekt, nie in der produktiven API.
/// </summary>
public sealed class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Test";
    public const string UserIdHeader = "X-Test-User-Id";
    public const string UserNameHeader = "X-Test-User-Name";
    public const string EmailHeader = "X-Test-User-Email";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var id = Request.Headers[UserIdHeader].ToString();
        if (string.IsNullOrWhiteSpace(id))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var userName = Request.Headers[UserNameHeader].ToString();
        var email = Request.Headers[EmailHeader].ToString();
        var user = new TestUser(id, string.IsNullOrEmpty(userName) ? id : userName, email);

        var principal = new ClaimsPrincipal(new ClaimsIdentity(user.ToClaims(), SchemeName));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, SchemeName)));
    }
}

public static class TestAuthenticationServiceCollectionExtensions
{
    /// <summary>
    /// Registriert das Test-Schema und macht es zum Standard – auch wenn die App
    /// später selbst JWT registriert (PostConfigure läuft nach der App-Konfiguration).
    /// </summary>
    public static IServiceCollection AddTestAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication()
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
        services.AddAuthorization();
        services.PostConfigure<AuthenticationOptions>(options =>
        {
            options.DefaultScheme = TestAuthHandler.SchemeName;
            options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
            options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
            options.DefaultForbidScheme = TestAuthHandler.SchemeName;
        });
        return services;
    }
}
