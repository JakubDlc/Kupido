using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests.Favorites;

/// <summary>REQ-FAV-01: Favoriten-API (Merken, Entfernen, eigene Liste, nur eingeloggt).</summary>
public sealed class FavoritesApiTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private static string FavoriteUrl(Guid listingId) => $"/api/favorites/{listingId}";

    // --- Inserat merken ---

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task AddFavorite_ExistingListing_Returns204AndAppearsInList()
    {
        var listing = await CreateListingAsync("Fahrrad");
        using var client = await ClientForNewUserAsync();

        using var response = await client.PutAsync(FavoriteUrl(listing.Id), content: null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var page = await GetFavoritesAsync(client);
        var favorite = Assert.Single(page.Items);
        Assert.Equal(listing.Id, favorite.ListingId);
        Assert.Equal("Fahrrad", favorite.Title);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task AddFavorite_Twice_Returns204AndAppearsOnce()
    {
        var listing = await CreateListingAsync();
        using var client = await ClientForNewUserAsync();
        (await client.PutAsync(FavoriteUrl(listing.Id), null)).Dispose();

        using var second = await client.PutAsync(FavoriteUrl(listing.Id), null);

        Assert.Equal(HttpStatusCode.NoContent, second.StatusCode);
        var page = await GetFavoritesAsync(client);
        Assert.Single(page.Items);
        Assert.Equal(1, page.TotalCount);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task AddFavorite_UnknownListing_Returns404ProblemDetails()
    {
        using var client = await ClientForNewUserAsync();

        using var response = await client.PutAsync(FavoriteUrl(Guid.NewGuid()), null);

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
        Assert.Empty((await GetFavoritesAsync(client)).Items);
    }

    // --- Favorit entfernen ---

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task RemoveFavorite_Favorited_Returns204AndDisappearsFromList()
    {
        var listing = await CreateListingAsync();
        using var client = await ClientForNewUserAsync();
        (await client.PutAsync(FavoriteUrl(listing.Id), null)).Dispose();

        using var response = await client.DeleteAsync(FavoriteUrl(listing.Id));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty((await GetFavoritesAsync(client)).Items);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task RemoveFavorite_ByUserA_KeepsFavoriteOfUserB()
    {
        var listing = await CreateListingAsync();
        using var clientA = await ClientForNewUserAsync("a");
        using var clientB = await ClientForNewUserAsync("b");
        (await clientA.PutAsync(FavoriteUrl(listing.Id), null)).Dispose();
        (await clientB.PutAsync(FavoriteUrl(listing.Id), null)).Dispose();

        (await clientA.DeleteAsync(FavoriteUrl(listing.Id))).Dispose();

        Assert.Empty((await GetFavoritesAsync(clientA)).Items);
        Assert.Equal(listing.Id, Assert.Single((await GetFavoritesAsync(clientB)).Items).ListingId);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task RemoveFavorite_UnknownListing_Returns404ProblemDetails()
    {
        using var client = await ClientForNewUserAsync();

        using var response = await client.DeleteAsync(FavoriteUrl(Guid.NewGuid()));

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task RemoveFavorite_ExistingButNotFavorited_Returns204()
    {
        var listing = await CreateListingAsync();
        using var client = await ClientForNewUserAsync();

        using var response = await client.DeleteAsync(FavoriteUrl(listing.Id));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    // --- Eigene Favoritenliste abrufen ---

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task GetFavorites_ContainsOnlyOwnFavorites()
    {
        var listingX = await CreateListingAsync("X");
        var listingY = await CreateListingAsync("Y");
        using var clientA = await ClientForNewUserAsync("a");
        using var clientB = await ClientForNewUserAsync("b");
        (await clientA.PutAsync(FavoriteUrl(listingX.Id), null)).Dispose();
        (await clientB.PutAsync(FavoriteUrl(listingY.Id), null)).Dispose();

        var page = await GetFavoritesAsync(clientA);

        Assert.Equal(listingX.Id, Assert.Single(page.Items).ListingId);
        Assert.Equal(1, page.TotalCount);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task GetFavorites_Page2WithPageSize2_ReturnsOneOfThree()
    {
        using var client = await ClientForNewUserAsync();
        for (var i = 0; i < 3; i++)
        {
            var listing = await CreateListingAsync($"Inserat {i}");
            (await client.PutAsync(FavoriteUrl(listing.Id), null)).Dispose();
        }

        var page = await GetFavoritesAsync(client, "?page=2&pageSize=2");

        Assert.Single(page.Items);
        Assert.Equal(3, page.TotalCount);
        Assert.Equal(2, page.Page);
        Assert.Equal(2, page.PageSize);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task GetFavorites_NewestFavoriteFirst()
    {
        var older = await CreateListingAsync("älter");
        var newer = await CreateListingAsync("neuer");
        using var client = await ClientForNewUserAsync();
        (await client.PutAsync(FavoriteUrl(older.Id), null)).Dispose();
        (await client.PutAsync(FavoriteUrl(newer.Id), null)).Dispose();

        var page = await GetFavoritesAsync(client);

        Assert.Equal([newer.Id, older.Id], page.Items.Select(item => item.ListingId));
    }

    [Theory, Trait("Req", "REQ-FAV-01")]
    [InlineData("?page=0")]
    [InlineData("?pageSize=0")]
    [InlineData("?pageSize=101")]
    public async Task GetFavorites_InvalidPaging_Returns400(string query)
    {
        using var client = await ClientForNewUserAsync();

        using var response = await client.GetAsync("/api/favorites" + query);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
    }

    // --- Nur für eingeloggte Benutzer ---

    [Theory, Trait("Req", "REQ-FAV-01")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    [InlineData("GET")]
    public async Task FavoritesEndpoints_WithoutLogin_Return401(string method)
    {
        var listing = await CreateListingAsync();
        using var client = Factory.CreateAnonymousClient();
        var url = method == "GET" ? "/api/favorites" : FavoriteUrl(listing.Id);

        using var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // --- Hilfsmethoden ---

    private async Task<HttpClient> ClientForNewUserAsync(string? label = null) =>
        Factory.CreateClientAsUser(await Factory.CreateTestUserAsync(label));

    private async Task<Listing> CreateListingAsync(string title = "Inserat")
    {
        // Inserate brauchen einen Verkäufer (REQ-INS-01, #55).
        var seller = await Factory.CreateTestUserAsync("seller");
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = "Beschreibung",
            Price = 10m,
            Category = "Sonstiges",
            Location = "Wien",
            Condition = "gebraucht",
            ImageUrls = ["https://example.com/bild.jpg"],
            CreatedAt = DateTimeOffset.UtcNow,
            SellerId = seller.Id,
        };
        db.Listings.Add(listing);
        await db.SaveChangesAsync();
        return listing;
    }

    private static async Task<PagedResult<FavoriteDto>> GetFavoritesAsync(HttpClient client, string query = "")
    {
        var page = await client.GetFromJsonAsync<PagedResult<FavoriteDto>>("/api/favorites" + query);
        return page!;
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)expected, problem!.Status);
    }
}
