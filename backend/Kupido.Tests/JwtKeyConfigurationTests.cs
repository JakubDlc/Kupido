using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.DTOs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

/// <summary>
/// Verhalten ohne konfigurierten JWT-Schlüssel (Issue #93):
/// außerhalb von Production ein gemeinsamer Ersatzschlüssel, in Production kein Start.
/// </summary>
public sealed class JwtKeyConfigurationTests
{
    [Fact, Trait("Req", "REQ-AUTH-02")]
    public async Task Login_WithoutJwtKeyInDevelopment_ReturnsOkWithToken()
    {
        await using var application = new MissingJwtKeyApiFactory("Development");
        using var client = application.CreateClient();
        (await client.PostAsJsonAsync("/api/auth/register", Credentials())).EnsureSuccessStatusCode();

        var response = await client.PostAsJsonAsync("/api/auth/login", Credentials());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.False(string.IsNullOrWhiteSpace(body?.Token));
    }

    [Fact, Trait("Req", "REQ-NF-02")]
    public async Task ProtectedEndpoint_WithTokenFromFallbackKeyInDevelopment_IsAccessible()
    {
        await using var application = new MissingJwtKeyApiFactory("Development");
        using var client = application.CreateClient();
        (await client.PostAsJsonAsync("/api/auth/register", Credentials())).EnsureSuccessStatusCode();
        var login = await client.PostAsJsonAsync("/api/auth/login", Credentials());
        login.EnsureSuccessStatusCode();
        var body = await login.Content.ReadFromJsonAsync<LoginResponseDto>();
        client.DefaultRequestHeaders.Authorization = new("Bearer", body!.Token);

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-NF-02")]
    public async Task Startup_WithoutJwtKeyInProduction_FailsWithClearMessage()
    {
        await using var application = new MissingJwtKeyApiFactory("Production");

        var exception = Assert.ThrowsAny<Exception>(() => application.Server);

        var messages = string.Join(" | ", Flatten(exception).Select(e => e.Message));
        Assert.Contains("Jwt__Key", messages);
        Assert.Contains("Production", messages);
    }

    private static IEnumerable<Exception> Flatten(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            yield return current;
        }
    }

    private static AuthCredentialsDto Credentials() => new()
    {
        Email = "person@example.com",
        Password = "Password123!",
    };
}

/// <summary>
/// App-Factory ohne JWT-Schlüssel, mit wählbarer Umgebung und In-Memory-Datenbank.
/// </summary>
public sealed class MissingJwtKeyApiFactory(string environment) : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"KupidoJwtKey-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(environment);
        builder.UseSetting("Jwt:Key", string.Empty);
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Host=unused;Database=unused;Username=unused;Password=unused");
        builder.ConfigureServices(services =>
        {
            var descriptors = services.Where(service =>
                service.ServiceType == typeof(DbContextOptions<KupidoDbContext>) ||
                service.ServiceType == typeof(DbContextOptions) ||
                (service.ServiceType.IsGenericType &&
                 service.ServiceType.GetGenericTypeDefinition().Name == "IDbContextOptionsConfiguration`1"))
                .ToList();
            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }
            services.AddDbContext<KupidoDbContext>(options => options.UseInMemoryDatabase(_databaseName));
        });
    }
}
