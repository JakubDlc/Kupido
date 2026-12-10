using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Dtos;
using Kupido.Tests.Infrastructure;

namespace Kupido.Tests;

/// <summary>
/// Detailseite eines Inserats (REQ-INS-04): öffentlich abrufbar, mit allen Daten,
/// Bildern und dem Namen des Verkäufers aus dessen Profil.
/// </summary>
public sealed class ListingsDetailTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    [Fact, Trait("Req", "REQ-INS-04")]
    public async Task GetListing_WithoutLogin_Returns200WithAllDataAndSellerName()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        using var sellerClient = Factory.CreateClientAsUser(seller);
        await SetSellerNameAsync(sellerClient, "Anna Muster");
        var created = await CreateListingAsync(sellerClient, "Fahrrad");

        using var anonymous = Factory.CreateAnonymousClient();
        using var response = await anonymous.GetAsync($"/api/listings/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var detail = await response.Content.ReadFromJsonAsync<ListingDetailDto>();
        Assert.NotNull(detail);
        Assert.Equal(created.Id, detail.Id);
        Assert.Equal("Fahrrad", detail.Title);
        Assert.Equal("Gebrauchtes Stadtrad, kaum gefahren.", detail.Description);
        Assert.Equal(149.90m, detail.Price);
        Assert.Equal("Sport", detail.Category);
        Assert.Equal("Wien", detail.Location);
        Assert.Equal("Gebraucht", detail.Condition);
        Assert.Equal(seller.Id, detail.SellerId);
        Assert.Equal("Anna Muster", detail.SellerName);
        Assert.False(detail.IsSold);
        Assert.NotEqual(default, detail.CreatedAt);
    }

    [Fact, Trait("Req", "REQ-INS-04")]
    public async Task GetListing_ReturnsAllImageUrls()
    {
        var seller = await Factory.CreateTestUserAsync("images");
        using var sellerClient = Factory.CreateClientAsUser(seller);
        string[] images =
        [
            "https://example.invalid/fahrrad-1.jpg",
            "https://example.invalid/fahrrad-2.jpg",
            "https://example.invalid/fahrrad-3.jpg"
        ];
        var created = await CreateListingAsync(sellerClient, "Fahrrad", images);

        using var anonymous = Factory.CreateAnonymousClient();
        var detail = await anonymous.GetFromJsonAsync<ListingDetailDto>($"/api/listings/{created.Id}");

        Assert.NotNull(detail);
        Assert.Equal(images, detail.ImageUrls);
    }

    [Fact, Trait("Req", "REQ-INS-04")]
    public async Task GetListing_UnknownId_Returns404ProblemDetails()
    {
        using var anonymous = Factory.CreateAnonymousClient();

        using var response = await anonymous.GetAsync($"/api/listings/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private static async Task SetSellerNameAsync(HttpClient client, string name)
    {
        using var response = await client.PutAsJsonAsync("/api/users/me", new { name });
        response.EnsureSuccessStatusCode();
    }

    private static async Task<ListingDto> CreateListingAsync(
        HttpClient client, string title, IReadOnlyList<string>? imageUrls = null)
    {
        using var response = await client.PostAsJsonAsync("/api/listings", new
        {
            title,
            description = "Gebrauchtes Stadtrad, kaum gefahren.",
            price = 149.90m,
            category = "Sport",
            location = "Wien",
            condition = "Gebraucht",
            imageUrls = imageUrls ?? ["https://example.invalid/fahrrad-1.jpg"]
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ListingDto>())!;
    }
}
