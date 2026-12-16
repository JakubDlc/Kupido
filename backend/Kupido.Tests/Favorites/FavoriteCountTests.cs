using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests.Favorites;

/// <summary>REQ-FAV-02: Anzahl der Merkungen in der öffentlichen Detailansicht eines Inserats.</summary>
public sealed class FavoriteCountTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    [Fact, Trait("Req", "REQ-FAV-02")]
    public async Task GetListing_FavoritedByTwo_ReturnsCount2ToGuestWithoutNames()
    {
        var listing = await CreateListingAsync();
        var a = await Factory.CreateTestUserAsync("fav-a");
        var b = await Factory.CreateTestUserAsync("fav-b");
        await FavoriteAsync(a, listing.Id);
        await FavoriteAsync(b, listing.Id);
        using var anonymous = Factory.CreateAnonymousClient();

        using var response = await anonymous.GetAsync($"/api/listings/{listing.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        var detail = await response.Content.ReadFromJsonAsync<ListingDetailDto>();
        Assert.Equal(2, detail!.FavoriteCount);
        foreach (var user in new[] { a, b })
        {
            Assert.DoesNotContain(user.Id.ToString(), json, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(user.Email, json, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact, Trait("Req", "REQ-FAV-02")]
    public async Task GetListing_NotFavorited_ReturnsCount0()
    {
        var listing = await CreateListingAsync();

        Assert.Equal(0, await GetFavoriteCountAsync(listing.Id));
    }

    [Fact, Trait("Req", "REQ-FAV-02")]
    public async Task GetListing_AfterAddAndRemove_CountFollows()
    {
        var listing = await CreateListingAsync();
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("fav"));

        (await client.PutAsync($"/api/favorites/{listing.Id}", null)).EnsureSuccessStatusCode();
        Assert.Equal(1, await GetFavoriteCountAsync(listing.Id));

        (await client.DeleteAsync($"/api/favorites/{listing.Id}")).EnsureSuccessStatusCode();
        Assert.Equal(0, await GetFavoriteCountAsync(listing.Id));
    }

    [Fact, Trait("Req", "REQ-FAV-02")]
    public async Task GetListing_FavoritesOfOtherListings_DoNotCount()
    {
        var x = await CreateListingAsync();
        var y = await CreateListingAsync();
        await FavoriteAsync(await Factory.CreateTestUserAsync("fav"), x.Id);

        Assert.Equal(0, await GetFavoriteCountAsync(y.Id));
        Assert.Equal(1, await GetFavoriteCountAsync(x.Id));
    }

    private async Task<int> GetFavoriteCountAsync(Guid listingId)
    {
        using var anonymous = Factory.CreateAnonymousClient();
        var detail = await anonymous.GetFromJsonAsync<ListingDetailDto>($"/api/listings/{listingId}");
        return detail!.FavoriteCount;
    }

    private async Task FavoriteAsync(TestUser user, Guid listingId)
    {
        using var client = Factory.CreateClientAsUser(user);
        using var response = await client.PutAsync($"/api/favorites/{listingId}", null);
        response.EnsureSuccessStatusCode();
    }

    private async Task<Listing> CreateListingAsync()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            Title = "Inserat",
            Description = "Beschreibung",
            Price = 10m,
            Category = "Sonstiges",
            Location = "Wien",
            Condition = "gebraucht",
            CreatedAt = DateTimeOffset.UtcNow,
            SellerId = seller.Id,
        };
        db.Listings.Add(listing);
        await db.SaveChangesAsync();
        return listing;
    }
}
