using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

/// <summary>REQ-INS-03: Der Besitzer löscht sein Inserat oder markiert es als verkauft.</summary>
public sealed class ListingsDeleteTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task DeleteListing_AsOwner_Returns204AndRemovesListing()
    {
        using var client = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(client);

        using var response = await client.DeleteAsync($"{Route}/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(await ListingExistsAsync(created.Id));
        Assert.Empty(await GetListingsAsync());
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task DeleteListing_AsOwner_RemovesListingFromEveryListingQuery()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(ownerClient);
        using var otherClient = await ClientForNewUserAsync("other");
        using var favorite = await otherClient.PutAsync($"/api/favorites/{created.Id}", null);
        Assert.Equal(HttpStatusCode.NoContent, favorite.StatusCode);

        using var response = await ownerClient.DeleteAsync($"{Route}/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        // Die Suche liest Inserate aus dieser Tabelle; ohne Zeile kann sie das Inserat nicht liefern.
        Assert.Empty(await GetListingsAsync());
        Assert.Empty(await GetFavoritesAsync());
        // Auch andere Module finden das Inserat nicht mehr (hier: Merkliste prüft die Existenz).
        using var addFavorite = await otherClient.PutAsync($"/api/favorites/{created.Id}", null);
        Assert.Equal(HttpStatusCode.NotFound, addFavorite.StatusCode);
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task DeleteListing_AsOtherUser_Returns403AndKeepsListing()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(ownerClient);
        using var otherClient = await ClientForNewUserAsync("other");

        using var response = await otherClient.DeleteAsync($"{Route}/{created.Id}");

        await AssertProblemAsync(response, HttpStatusCode.Forbidden);
        Assert.True(await ListingExistsAsync(created.Id));
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task DeleteListing_WithoutLogin_Returns401AndKeepsListing()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(ownerClient);
        using var anonymous = Factory.CreateAnonymousClient();

        using var response = await anonymous.DeleteAsync($"{Route}/{created.Id}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.True(await ListingExistsAsync(created.Id));
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task DeleteListing_UnknownListing_Returns404ProblemDetails()
    {
        using var client = await ClientForNewUserAsync("owner");

        using var response = await client.DeleteAsync($"{Route}/{Guid.NewGuid()}");

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task DeleteListing_WithConversation_Returns409AndKeepsListingAndMessages()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(ownerClient);
        using var buyerClient = await ClientForNewUserAsync("buyer");
        using var message = await buyerClient.PostAsJsonAsync(
            $"{Route}/{created.Id}/messages", new { content = "Ist das Fahrrad noch zu haben?" });
        Assert.Equal(HttpStatusCode.Created, message.StatusCode);

        using var response = await ownerClient.DeleteAsync($"{Route}/{created.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)HttpStatusCode.Conflict, problem!.Status);
        Assert.Contains("Konversation", problem.Detail, StringComparison.OrdinalIgnoreCase);
        Assert.True(await ListingExistsAsync(created.Id));
        Assert.Equal(1, await CountConversationsAsync(created.Id));
        Assert.Equal(1, await CountMessagesAsync());
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task DeleteListing_SecondTime_Returns404()
    {
        using var client = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(client);
        using var first = await client.DeleteAsync($"{Route}/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);

        using var second = await client.DeleteAsync($"{Route}/{created.Id}");

        await AssertProblemAsync(second, HttpStatusCode.NotFound);
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task MarkListingAsSold_AsOwner_Returns200AndPersistsFlag()
    {
        using var client = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(client);
        Assert.False(created.IsSold);

        using var response = await client.PostAsync($"{Route}/{created.Id}/sold", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var sold = await response.Content.ReadFromJsonAsync<ListingDto>();
        Assert.NotNull(sold);
        Assert.Equal(created.Id, sold.Id);
        Assert.True(sold.IsSold);
        Assert.True((await GetStoredListingAsync(created.Id)).IsSold);
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task MarkListingAsSold_Twice_Returns200AndStaysSold()
    {
        using var client = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(client);
        using var first = await client.PostAsync($"{Route}/{created.Id}/sold", null);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        using var second = await client.PostAsync($"{Route}/{created.Id}/sold", null);

        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var sold = await second.Content.ReadFromJsonAsync<ListingDto>();
        Assert.True(sold!.IsSold);
        Assert.True((await GetStoredListingAsync(created.Id)).IsSold);
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task MarkListingAsSold_AsOtherUser_Returns403AndKeepsListingUnsold()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(ownerClient);
        using var otherClient = await ClientForNewUserAsync("other");

        using var response = await otherClient.PostAsync($"{Route}/{created.Id}/sold", null);

        await AssertProblemAsync(response, HttpStatusCode.Forbidden);
        Assert.False((await GetStoredListingAsync(created.Id)).IsSold);
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task MarkListingAsSold_WithoutLogin_Returns401AndKeepsListingUnsold()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(ownerClient);
        using var anonymous = Factory.CreateAnonymousClient();

        using var response = await anonymous.PostAsync($"{Route}/{created.Id}/sold", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.False((await GetStoredListingAsync(created.Id)).IsSold);
    }

    [Fact, Trait("Req", "REQ-INS-03")]
    public async Task MarkListingAsSold_UnknownListing_Returns404ProblemDetails()
    {
        using var client = await ClientForNewUserAsync("owner");

        using var response = await client.PostAsync($"{Route}/{Guid.NewGuid()}/sold", null);

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    // --- Hilfsmethoden ---

    private async Task<HttpClient> ClientForNewUserAsync(string? label = null) =>
        Factory.CreateClientAsUser(await Factory.CreateTestUserAsync(label));

    private static async Task<ListingDto> CreateListingAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync(Route, Payload());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ListingDto>())!;
    }

    private async Task<bool> ListingExistsAsync(Guid id)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        return await db.Listings.AsNoTracking().AnyAsync(listing => listing.Id == id);
    }

    private async Task<Listing> GetStoredListingAsync(Guid id)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        return await db.Listings.AsNoTracking().SingleAsync(listing => listing.Id == id);
    }

    private async Task<IReadOnlyList<Listing>> GetListingsAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        return await db.Listings.AsNoTracking().ToListAsync();
    }

    private async Task<int> CountConversationsAsync(Guid listingId)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        return await db.Conversations.AsNoTracking().CountAsync(conversation => conversation.ListingId == listingId);
    }

    private async Task<int> CountMessagesAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        return await db.Messages.AsNoTracking().CountAsync();
    }

    private async Task<IReadOnlyList<Favorite>> GetFavoritesAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        return await db.Favorites.AsNoTracking().ToListAsync();
    }

    private static Dictionary<string, object?> Payload() => new()
    {
        ["title"] = "Fahrrad",
        ["description"] = "Gebrauchtes Stadtrad, kaum gefahren.",
        ["price"] = 149.90m,
        ["category"] = "Sport",
        ["location"] = "Wien",
        ["condition"] = "Gebraucht",
        ["imageUrls"] = new List<string> { "https://example.invalid/fahrrad-1.jpg" }
    };

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)expected, problem!.Status);
    }
}
