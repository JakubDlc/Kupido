using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Kupido.Api.Data;
using Kupido.Api.DTOs;
using Kupido.Api.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Kupido.Tests;

public sealed class AuthTests(AuthApiFactory application) : IClassFixture<AuthApiFactory>, IAsyncLifetime
{
    public async Task InitializeAsync()
    {
        await using var scope = application.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact, Trait("Req", "REQ-AUTH-001")]
    public async Task Register_WithValidData_ReturnsCreatedAndStoresBcryptHash()
    {
        using var client = application.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", Credentials());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("Password", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("PasswordHash", body, StringComparison.OrdinalIgnoreCase);

        await using var scope = application.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var user = await db.Users.SingleAsync();
        Assert.NotEqual("Password123!", user.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("Password123!", user.PasswordHash));
    }

    [Fact, Trait("Req", "REQ-AUTH-001")]
    public async Task Register_WithDuplicateEmail_ReturnsBadRequest()
    {
        using var client = application.CreateClient();
        await client.PostAsJsonAsync("/api/auth/register", Credentials());

        var response = await client.PostAsJsonAsync("/api/auth/register", Credentials());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-AUTH-001")]
    public async Task Register_WithShortPassword_ReturnsBadRequest()
    {
        using var client = application.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register", new AuthCredentialsDto
        {
            Email = "short@example.com",
            Password = "short",
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-AUTH-002")]
    public async Task Login_WithValidCredentials_ReturnsJwt()
    {
        using var client = await RegisteredClientAsync();

        var response = await client.PostAsJsonAsync("/api/auth/login", Credentials());
        var body = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(body?.Token);
        Assert.DoesNotContain("Password", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact, Trait("Req", "REQ-AUTH-002")]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        using var client = await RegisteredClientAsync();

        var response = await client.PostAsJsonAsync("/api/auth/login", new AuthCredentialsDto
        {
            Email = "person@example.com",
            Password = "WrongPassword123!",
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-AUTH-002")]
    public async Task Login_WithUnknownEmail_ReturnsUnauthorized()
    {
        using var client = application.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", Credentials("unknown@example.com"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-NF-002")]
    public async Task ProtectedEndpoint_WithValidJwt_IsAccessible()
    {
        using var client = await RegisteredClientAsync();
        var login = await client.PostAsJsonAsync("/api/auth/login", Credentials());
        var body = await login.Content.ReadFromJsonAsync<LoginResponseDto>();
        client.DefaultRequestHeaders.Authorization = new("Bearer", body!.Token);

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-NF-002")]
    public async Task ProtectedEndpoint_WithoutJwt_ReturnsUnauthorized()
    {
        using var client = application.CreateClient();

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-NF-002")]
    public async Task ProtectedEndpoint_WithInvalidOrExpiredJwt_ReturnsUnauthorized()
    {
        using var client = application.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", CreateExpiredToken());

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<HttpClient> RegisteredClientAsync()
    {
        var client = application.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", Credentials());
        response.EnsureSuccessStatusCode();
        return client;
    }

    private static AuthCredentialsDto Credentials(string email = "person@example.com") => new()
    {
        Email = email,
        Password = "Password123!",
    };

    private static string CreateExpiredToken()
    {
        var token = new JwtSecurityToken(
            issuer: "Kupido.Api",
            audience: "Kupido.Frontend",
            claims: [new Claim(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString())],
            expires: DateTime.UtcNow.AddMinutes(-5),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes("test-signing-key-that-is-long-enough")),
                SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public sealed class AuthApiFactory : WebApplicationFactory<Program>
{
    private const string DatabaseName = "KupidoAuthTests";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:Key", "test-signing-key-that-is-long-enough");
        builder.UseSetting("Jwt:Issuer", "Kupido.Api");
        builder.UseSetting("Jwt:Audience", "Kupido.Frontend");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Host=unused;Database=unused;Username=unused;Password=unused",
            ["Jwt:Key"] = "test-signing-key-that-is-long-enough",
            ["Jwt:Issuer"] = "Kupido.Api",
            ["Jwt:Audience"] = "Kupido.Frontend",
            ["Jwt:ExpiryMinutes"] = "60",
        }));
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
            services.AddDbContext<KupidoDbContext>(options => options.UseInMemoryDatabase(DatabaseName));
        });
    }
}
