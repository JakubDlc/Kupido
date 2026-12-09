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

/// <summary>REQ-INS-02: Der Besitzer bearbeitet sein Inserat, fremde Inserate liefern 403.</summary>
public sealed class ListingsUpdateTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-INS-02")]
    public async Task CreateListing_WhileLoggedIn_StoresSellerAsOwner()
    {
        var owner = await Factory.CreateTestUserAsync("owner");
        using var client = Factory.CreateClientAsUser(owner);

        var created = await CreateListingAsync(client);

        var stored = await GetStoredListingAsync(created.Id);
        Assert.Equal(owner.Id, stored.SellerId);
    }

    [Fact, Trait("Req", "REQ-INS-02")]
    public async Task UpdateListing_AsOwner_Returns200AndPersistsChanges()
    {
        using var client = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(client);

        using var response = await client.PutAsJsonAsync(
            $"{Route}/{created.Id}",
            Payload("Rennrad", 199.90m, "Graz", FiveImages()));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<ListingDto>();
        Assert.NotNull(updated);
        Assert.Equal(created.Id, updated.Id);
        Assert.Equal("Rennrad", updated.Title);
        Assert.Equal(199.90m, updated.Price);
        Assert.Equal("Graz", updated.Location);
        Assert.Equal(5, updated.ImageUrls.Count);

        var stored = await GetStoredListingAsync(created.Id);
        Assert.Equal("Rennrad", stored.Title);
        Assert.Equal("Gebrauchtes Stadtrad, kaum gefahren.", stored.Description);
        Assert.Equal(199.90m, stored.Price);
        Assert.Equal("Graz", stored.Location);
        Assert.Equal(5, stored.ImageUrls.Count);
    }

    [Fact, Trait("Req", "REQ-INS-02")]
    public async Task UpdateListing_AsOtherUser_Returns403AndKeepsListing()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(ownerClient);
        using var otherClient = await ClientForNewUserAsync("other");

        using var response = await otherClient.PutAsJsonAsync($"{Route}/{created.Id}", Payload("Gekapert", 1m));

        await AssertProblemAsync(response, HttpStatusCode.Forbidden);
        var stored = await GetStoredListingAsync(created.Id);
        Assert.Equal("Fahrrad", stored.Title);
        Assert.Equal(149.90m, stored.Price);
    }

    [Fact, Trait("Req", "REQ-INS-02")]
    public async Task UpdateListing_WithoutLogin_Returns401()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(ownerClient);
        using var anonymous = Factory.CreateAnonymousClient();

        using var response = await anonymous.PutAsJsonAsync($"{Route}/{created.Id}", Payload("Gekapert", 1m));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Fahrrad", (await GetStoredListingAsync(created.Id)).Title);
    }

    [Fact, Trait("Req", "REQ-INS-02")]
    public async Task UpdateListing_UnknownListing_Returns404ProblemDetails()
    {
        using var client = await ClientForNewUserAsync("owner");

        using var response = await client.PutAsJsonAsync($"{Route}/{Guid.NewGuid()}", Payload());

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Theory, Trait("Req", "REQ-INS-02")]
    [InlineData("title")]
    [InlineData("price")]
    [InlineData("location")]
    public async Task UpdateListing_MissingRequiredField_Returns400AndKeepsListing(string missingField)
    {
        using var client = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(client);
        var payload = Payload("Rennrad", 199.90m);
        payload.Remove(missingField);

        using var response = await client.PutAsJsonAsync($"{Route}/{created.Id}", payload);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        var stored = await GetStoredListingAsync(created.Id);
        Assert.Equal("Fahrrad", stored.Title);
        Assert.Equal(149.90m, stored.Price);
    }

    [Fact, Trait("Req", "REQ-INS-02")]
    public async Task UpdateListing_WithSixImages_Returns400AndKeepsListing()
    {
        using var client = await ClientForNewUserAsync("owner");
        var created = await CreateListingAsync(client);

        using var response = await client.PutAsJsonAsync(
            $"{Route}/{created.Id}",
            Payload(imageUrls: SixImages()));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Single((await GetStoredListingAsync(created.Id)).ImageUrls);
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

    private async Task<Listing> GetStoredListingAsync(Guid id)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        return await db.Listings.AsNoTracking().SingleAsync(listing => listing.Id == id);
    }

    private static Dictionary<string, object?> Payload(
        string title = "Fahrrad",
        decimal price = 149.90m,
        string location = "Wien",
        IReadOnlyList<string>? imageUrls = null) => new()
    {
        ["title"] = title,
        ["description"] = "Gebrauchtes Stadtrad, kaum gefahren.",
        ["price"] = price,
        ["category"] = "Sport",
        ["location"] = location,
        ["condition"] = "Gebraucht",
        ["imageUrls"] = imageUrls?.ToList() ?? ["https://example.invalid/fahrrad-1.jpg"]
    };

    private static List<string> FiveImages() =>
    [
        "https://example.invalid/fahrrad-1.jpg",
        "https://example.invalid/fahrrad-2.jpg",
        "https://example.invalid/fahrrad-3.jpg",
        "https://example.invalid/fahrrad-4.jpg",
        "https://example.invalid/fahrrad-5.jpg"
    ];

    private static List<string> SixImages() =>
        [.. FiveImages(), "https://example.invalid/fahrrad-6.jpg"];

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)expected, problem!.Status);
    }
}
