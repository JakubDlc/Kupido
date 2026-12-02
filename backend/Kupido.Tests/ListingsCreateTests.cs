using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Dtos;

namespace Kupido.Tests;

public sealed class ListingsCreateTests
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithAllRequiredFields_Returns201AndPersistsListing()
    {
        using var factory = new ListingsApiFactory();
        using var client = factory.CreateClient();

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

        var stored = Assert.Single(await factory.GetListingsAsync());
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
        using var factory = new ListingsApiFactory();
        using var client = factory.CreateClient();
        var payload = ValidPayload();
        payload.Remove(missingField);

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Empty(await factory.GetListingsAsync());
    }

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithBlankTitle_Returns400AndPersistsNothing()
    {
        using var factory = new ListingsApiFactory();
        using var client = factory.CreateClient();
        var payload = ValidPayload();
        payload["title"] = "   ";

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await factory.GetListingsAsync());
    }

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithZeroPrice_Returns400AndPersistsNothing()
    {
        using var factory = new ListingsApiFactory();
        using var client = factory.CreateClient();
        var payload = ValidPayload();
        payload["price"] = 0m;

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await factory.GetListingsAsync());
    }

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithFiveImages_Returns201AndPersistsAllImages()
    {
        using var factory = new ListingsApiFactory();
        using var client = factory.CreateClient();
        var payload = ValidPayload();
        payload["imageUrls"] = FiveImages();

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var stored = Assert.Single(await factory.GetListingsAsync());
        Assert.Equal(5, stored.ImageUrls.Count);
    }

    [Fact, Trait("Req", "REQ-INS-01")]
    public async Task CreateListing_WithSixImages_Returns400AndPersistsNothing()
    {
        using var factory = new ListingsApiFactory();
        using var client = factory.CreateClient();
        var payload = ValidPayload();
        payload["imageUrls"] = FiveImages().Append("https://example.invalid/fahrrad-6.jpg").ToList();

        using var response = await client.PostAsJsonAsync(Route, payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await factory.GetListingsAsync());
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
