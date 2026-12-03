using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.DTOs;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests.Infrastructure;

/// <summary>
/// REQ-NF-03: Test-User-Helper für angemeldete und anonyme Clients.
/// </summary>
public sealed class TestUserHelperTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    [Fact, Trait("Req", "REQ-NF-03")]
    public async Task ClientAsUser_ProtectedEndpoint_IsAuthenticatedAsThatUser()
    {
        var user = await Factory.CreateTestUserAsync("anna");
        using var client = Factory.CreateClientAsUser(user);

        using var response = await client.GetAsync(WhoAmIController.Route);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var me = await response.Content.ReadFromJsonAsync<WhoAmIResponse>();
        Assert.Equal(user.Id.ToString(), me!.UserId);
        Assert.Equal(user.Email, me.Email);
    }

    [Fact, Trait("Req", "REQ-NF-03")]
    public async Task AnonymousClient_ProtectedEndpoint_Returns401()
    {
        using var client = Factory.CreateAnonymousClient();

        using var response = await client.GetAsync(WhoAmIController.Route);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-NF-03")]
    public async Task TwoUsers_AreDistinguishable()
    {
        var userA = await Factory.CreateTestUserAsync("a");
        var userB = await Factory.CreateTestUserAsync("b");
        using var clientA = Factory.CreateClientAsUser(userA);
        using var clientB = Factory.CreateClientAsUser(userB);

        var meA = await clientA.GetFromJsonAsync<WhoAmIResponse>(WhoAmIController.Route);
        var meB = await clientB.GetFromJsonAsync<WhoAmIResponse>(WhoAmIController.Route);

        Assert.NotEqual(userA.Id, userB.Id);
        Assert.Equal(userA.Id.ToString(), meA!.UserId);
        Assert.Equal(userB.Id.ToString(), meB!.UserId);
    }

    [Fact, Trait("Req", "REQ-NF-03")]
    public async Task CreateTestUser_ExistsInUsersTable()
    {
        var user = await Factory.CreateTestUserAsync("db");

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var stored = await db.Users.SingleAsync(u => u.Id == user.Id);
        Assert.Equal(user.Email, stored.Email);
    }

    [Fact, Trait("Req", "REQ-NF-03")]
    public async Task ClientAsUser_RealAuthMeEndpoint_ReturnsSeededUser()
    {
        // /api/auth/me aus #12 liest die User-Id aus den Claims und lädt den User aus der Datenbank.
        var user = await Factory.CreateTestUserAsync("me");
        using var client = Factory.CreateClientAsUser(user);

        var me = await client.GetFromJsonAsync<AuthUserDto>("/api/auth/me");

        Assert.Equal(user.Id, me!.Id);
        Assert.Equal(user.Email, me.Email);
    }

    [Fact, Trait("Req", "REQ-NF-03")]
    public async Task TestUserClaims_MatchClaimsOfRealJwt()
    {
        var user = await Factory.CreateTestUserAsync("jwt");
        using var anonymous = Factory.CreateAnonymousClient();
        using var loginResponse = await anonymous.PostAsJsonAsync("/api/auth/login",
            new AuthCredentialsDto { Email = user.Email, Password = TestUser.Password });
        loginResponse.EnsureSuccessStatusCode();
        var login = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();

        using var jwtClient = Factory.CreateAnonymousClient();
        jwtClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        var jwtClaims = await jwtClient.GetFromJsonAsync<List<ClaimResponse>>(WhoAmIController.JwtClaimsRoute);

        using var testClient = Factory.CreateClientAsUser(user);
        var testClaims = await testClient.GetFromJsonAsync<List<ClaimResponse>>(WhoAmIController.ClaimsRoute);

        Assert.Equal(jwtClaims, testClaims);
    }

    [Fact, Trait("Req", "REQ-NF-03")]
    public async Task CreateTestUser_WithRegisteredSeeder_UsesSeededUser()
    {
        // Ein eigener Seeder ersetzt den Standard-Seeder (z. B. für Benutzer mit zusätzlichen Daten).
        await using var factory = Factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services =>
                services.AddScoped<ITestUserSeeder, FixedIdSeeder>()));

        var user = await factory.CreateTestUserAsync("seeded");
        using var client = factory.CreateClientAsUser(user);
        var me = await client.GetFromJsonAsync<WhoAmIResponse>(WhoAmIController.Route);

        Assert.Equal(FixedIdSeeder.SeededId, user.Id);
        Assert.Equal(FixedIdSeeder.SeededId.ToString(), me!.UserId);
    }

    private sealed class FixedIdSeeder : ITestUserSeeder
    {
        public static readonly Guid SeededId = Guid.Parse("00000000-0000-0000-0000-000000000042");

        public Task<TestUser> SeedAsync(TestUser requested, CancellationToken cancellationToken) =>
            Task.FromResult(requested with { Id = SeededId });
    }
}
