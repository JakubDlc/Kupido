using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

public sealed class ListingsCategoryFilterTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-SRCH-02")]
    public async Task SearchListings_FiltersExactCategoryIgnoringCase()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var matches = CreateListing(1, seller.Id, "Sport", "Mountain bike");
        var similarCategory = CreateListing(2, seller.Id, "Sportswear", "Running jacket");
        var differentCategory = CreateListing(3, seller.Id, "Home", "Desk lamp");
        await SeedListingsAsync(matches, similarCategory, differentCategory);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?category=sPoRt");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal(new[] { matches.Id }, result.Items.Select(item => item.Id));
    }

    [Fact, Trait("Req", "REQ-SRCH-02")]
    public async Task SearchListings_CombinesCategoryWithTextSearch()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var matchingListing = CreateListing(1, seller.Id, "Sport", "Red bicycle");
        var wrongCategory = CreateListing(2, seller.Id, "Home", "Red bicycle");
        var wrongText = CreateListing(3, seller.Id, "Sport", "Blue helmet");
        await SeedListingsAsync(matchingListing, wrongCategory, wrongText);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?q=bIcYcLe&category=SPORT");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal(new[] { matchingListing.Id }, result.Items.Select(item => item.Id));
    }

    [Fact, Trait("Req", "REQ-SRCH-02")]
    public async Task SearchListings_EmptyCategoryDoesNotFilterResults()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var firstListing = CreateListing(1, seller.Id, "Sport", "Red bicycle");
        var secondListing = CreateListing(2, seller.Id, "Home", "Red bicycle");
        await SeedListingsAsync(firstListing, secondListing);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?q=bicycle&category=%20%20");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
    }

    [Fact, Trait("Req", "REQ-SRCH-02")]
    public async Task SearchListings_AppliesCategoryBeforePagingAndCounting()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var matchingListings = Enumerable.Range(1, 3)
            .Select(index => CreateListing(index, seller.Id, "Sport", $"Bicycle {index}"))
            .ToArray();
        var otherCategoryListings = Enumerable.Range(4, 2)
            .Select(index => CreateListing(index, seller.Id, "Home", $"Bicycle {index}"))
            .ToArray();
        await SeedListingsAsync(matchingListings.Concat(otherCategoryListings).ToArray());

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?category=sport&page=2&pageSize=2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        var item = Assert.Single(result.Items);
        Assert.Contains(item.Id, matchingListings.Select(listing => listing.Id));
    }

    private async Task SeedListingsAsync(params Listing[] listings)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        context.Listings.AddRange(listings);
        await context.SaveChangesAsync();
    }

    private static Listing CreateListing(int id, Guid sellerId, string category, string description) =>
        new()
        {
            Id = Guid.Parse($"00000000-0000-0000-0000-{id:D12}"),
            Title = $"Listing {id}",
            Description = description,
            Price = 10,
            Category = category,
            Location = "Wien",
            Condition = "Gebraucht",
            CreatedAt = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero),
            SellerId = sellerId
        };
}
