using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

/// <summary>
/// Inserat erstellen (REQ-INS-01). Läuft gegen die Testdatenbank, damit der Fremdschlüssel
/// auf den Verkäufer geprüft wird; Requests werden als Test-User gesendet (#55).
/// </summary>
public sealed class ListingsCreateTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithAllRequiredFields_Returns201AndPersistsListing()
    {
        using var client = await ClientForNewUserAsync();

        using var response = await client.PostAsJsonAsync(Route, ValidPayload());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var listing = await response.Content.ReadFromJsonAsync<ListingDto>();
        Assert.NotNull(listing);
        Assert.NotEqual(Guid.Empty, listing.Id);
        Assert.Equal("Fahrrad", listing.Title);
        Assert.Equal(149.90m, listing.Price);
        Assert.Equal("Wien", listing.Location);
        Assert.Equal("Gebraucht", listing.Condition);
        Assert.Equal($"/api/listings/{listing.Id}", response.Headers.Location?.ToString());

        var stored = Assert.Single(await GetListingsAsync());
        Assert.Equal(listing.Id, stored.Id);
        Assert.Equal("Sport", stored.Category);
        Assert.Equal(149.90m, stored.Price);
    }

    [Theory, Trait("Req", "REQ-INS-01")]
    [InlineData("title")]
    [InlineData("description")]
    [InlineData("price")]
    [InlineData("category")]
    [InlineData("location")]
    [InlineData("condition")]
    public async Task CreateListing_MissingRequiredField_Returns400AndPersistsNothing(string missingField)
    {
        using var client = await ClientForNewUserAsync();
        var payload = ValidPayload();
        payload.Remove(missingField);

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Empty(await GetListingsAsync());
    }

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithBlankTitle_Returns400AndPersistsNothing()
    {
        using var client = await ClientForNewUserAsync();
        var payload = ValidPayload();
        payload["title"] = "   ";

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await GetListingsAsync());
    }

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithZeroPrice_Returns400AndPersistsNothing()
    {
        using var client = await ClientForNewUserAsync();
        var payload = ValidPayload();
        payload["price"] = 0m;

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await GetListingsAsync());
    }

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithFiveImages_Returns201AndPersistsAllImages()
    {
        using var client = await ClientForNewUserAsync();
        var payload = ValidPayload();
        payload["imageUrls"] = FiveImages();

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var stored = Assert.Single(await GetListingsAsync());
        Assert.Equal(5, stored.ImageUrls.Count);
    }

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithSixImages_Returns400AndPersistsNothing()
    {
        using var client = await ClientForNewUserAsync();
        var payload = ValidPayload();
        payload["imageUrls"] = FiveImages().Append("https://example.invalid/fahrrad-6.jpg").ToList();

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await GetListingsAsync());
    }

    // --- Verkäufer am Inserat (#55) ---

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_AsLoggedInUser_SetsSellerToThatUser()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        using var client = Factory.CreateClientAsUser(seller);

        using var response = await client.PostAsJsonAsync(Route, ValidPayload());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var listing = await response.Content.ReadFromJsonAsync<ListingDto>();
        Assert.NotNull(listing);
        Assert.Equal(seller.Id, listing.SellerId);
        var stored = Assert.Single(await GetListingsAsync());
        Assert.Equal(seller.Id, stored.SellerId);
    }

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithForeignSellerIdInBody_IgnoresItAndUsesLoggedInUser()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var otherUser = await Factory.CreateTestUserAsync("other");
        using var client = Factory.CreateClientAsUser(seller);
        var payload = ValidPayload();
        payload["sellerId"] = otherUser.Id;

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var listing = await response.Content.ReadFromJsonAsync<ListingDto>();
        Assert.NotNull(listing);
        Assert.Equal(seller.Id, listing.SellerId);
        var stored = Assert.Single(await GetListingsAsync());
        Assert.Equal(seller.Id, stored.SellerId);
    }

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithoutLogin_Returns401AndPersistsNothing()
    {
        using var client = Factory.CreateAnonymousClient();

        using var response = await client.PostAsJsonAsync(Route, ValidPayload());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Empty(await GetListingsAsync());
    }

    // --- Hilfsmethoden ---

    private async Task<HttpClient> ClientForNewUserAsync() =>
        Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("seller"));

    private async Task<IReadOnlyList<Listing>> GetListingsAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        return await context.Listings.AsNoTracking().ToListAsync();
    }

    private static Dictionary<string, object?> ValidPayload() => new()
    {
        ["title"] = "Fahrrad",
        ["description"] = "Gebrauchtes Stadtrad, kaum gefahren.",
        ["price"] = 149.90m,
        ["category"] = "Sport",
        ["location"] = "Wien",
        ["condition"] = "Gebraucht",
        ["imageUrls"] = new List<string> { "https://example.invalid/fahrrad-1.jpg" }
    };

    private static List<string> FiveImages() =>
    [
        "https://example.invalid/fahrrad-1.jpg",
        "https://example.invalid/fahrrad-2.jpg",
        "https://example.invalid/fahrrad-3.jpg",
        "https://example.invalid/fahrrad-4.jpg",
        "https://example.invalid/fahrrad-5.jpg"
    ];
}
