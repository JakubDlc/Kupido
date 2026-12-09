using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

public sealed class ListingsPriceRangeFilterTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-SRCH-03")]
    public async Task SearchListings_FiltersInclusivePriceRange()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var listings = new[]
        {
            CreateListing(1, seller.Id, 10m),
            CreateListing(2, seller.Id, 20m),
            CreateListing(3, seller.Id, 30m),
            CreateListing(4, seller.Id, 40m)
        };
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?minPrice=20&maxPrice=30");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(
            listings.Skip(1).Take(2).Select(listing => listing.Id),
            result.Items.Select(item => item.Id));
    }

    [Fact, Trait("Req", "REQ-SRCH-03")]
    public async Task SearchListings_AppliesSinglePriceBoundariesAndLeavesUnfilteredSearchUnchanged()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var listings = new[]
        {
            CreateListing(1, seller.Id, 10m),
            CreateListing(2, seller.Id, 20m),
            CreateListing(3, seller.Id, 30m),
            CreateListing(4, seller.Id, 40m)
        };
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();

        using var minimumResponse = await client.GetAsync($"{Route}?minPrice=30");
        Assert.Equal(HttpStatusCode.OK, minimumResponse.StatusCode);
        var minimumResult = await minimumResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(minimumResult);
        Assert.Equal(listings.Skip(2).Select(listing => listing.Id), minimumResult.Items.Select(item => item.Id));

        using var maximumResponse = await client.GetAsync($"{Route}?maxPrice=20");
        Assert.Equal(HttpStatusCode.OK, maximumResponse.StatusCode);
        var maximumResult = await maximumResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(maximumResult);
        Assert.Equal(listings.Take(2).Select(listing => listing.Id), maximumResult.Items.Select(item => item.Id));

        using var unfilteredResponse = await client.GetAsync(Route);
        Assert.Equal(HttpStatusCode.OK, unfilteredResponse.StatusCode);
        var unfilteredResult = await unfilteredResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(unfilteredResult);
        Assert.Equal(4, unfilteredResult.TotalCount);
    }

    [Fact, Trait("Req", "REQ-SRCH-03")]
    public async Task SearchListings_AppliesPriceWithOtherFiltersBeforePaging()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var matchingListings = new[]
        {
            CreateListing(1, seller.Id, 20m),
            CreateListing(2, seller.Id, 30m),
            CreateListing(3, seller.Id, 40m)
        };
        var otherCategory = CreateListing(4, seller.Id, 30m, category: "Home");
        var otherText = CreateListing(5, seller.Id, 30m, description: "A helmet", title: "Helmet");
        await SeedListingsAsync([.. matchingListings, otherCategory, otherText]);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync(
            $"{Route}?q=bicycle&category=sport&minPrice=20&maxPrice=40&page=2&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        var item = Assert.Single(result.Items);
        Assert.Equal(matchingListings[1].Id, item.Id);
    }

    private async Task SeedListingsAsync(params Listing[] listings)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        context.Listings.AddRange(listings);
        await context.SaveChangesAsync();
    }

    private static Listing CreateListing(
        int id,
        Guid sellerId,
        decimal price,
        string category = "Sport",
        string description = "Red bicycle",
        string? title = null) =>
        new()
        {
            Id = Guid.Parse($"00000000-0000-0000-0000-{id:D12}"),
            Title = title ?? $"Bicycle {id}",
            Description = description,
            Price = price,
            Category = category,
            Location = "Wien",
            Condition = "Gebraucht",
            CreatedAt = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero),
            SellerId = sellerId
        };
}
