using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.TestHost;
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
        Assert.Equal(user.Id, me!.UserId);
        Assert.Equal("anna", me.UserName);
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
        Assert.Equal(userA.Id, meA!.UserId);
        Assert.Equal(userB.Id, meB!.UserId);
    }

    [Fact, Trait("Req", "REQ-NF-03")]
    public async Task CreateTestUser_WithRegisteredSeeder_UsesSeededUser()
    {
        // So bindet das Auth-Team (#12) später die echte User-Tabelle an.
        await using var factory = Factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services =>
                services.AddScoped<ITestUserSeeder, FixedIdSeeder>()));

        var user = await factory.CreateTestUserAsync("seeded");
        using var client = factory.CreateClientAsUser(user);
        var me = await client.GetFromJsonAsync<WhoAmIResponse>(WhoAmIController.Route);

        Assert.Equal(FixedIdSeeder.SeededId, user.Id);
        Assert.Equal(FixedIdSeeder.SeededId, me!.UserId);
    }

    private sealed class FixedIdSeeder : ITestUserSeeder
    {
        public const string SeededId = "42";

        public Task<TestUser> SeedAsync(TestUser requested, CancellationToken cancellationToken) =>
            Task.FromResult(requested with { Id = SeededId });
    }
}
