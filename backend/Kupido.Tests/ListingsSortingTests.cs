using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

public sealed class ListingsSortingTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-SRCH-06")]
    public async Task SearchListings_DefaultAndNewestSortUseStableOrder()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var baseTime = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var listings = new[]
        {
            CreateListing(1, seller.Id, 10m, baseTime),
            CreateListing(2, seller.Id, 30m, baseTime.AddMinutes(1)),
            CreateListing(3, seller.Id, 20m, baseTime.AddMinutes(1)),
            CreateListing(4, seller.Id, 40m, baseTime.AddMinutes(2))
        };
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();
        using var defaultResponse = await client.GetAsync(Route);
        using var newestResponse = await client.GetAsync($"{Route}?sort=NeWeSt");

        Assert.Equal(HttpStatusCode.OK, defaultResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newestResponse.StatusCode);
        var defaultResult = await defaultResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        var newestResult = await newestResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(defaultResult);
        Assert.NotNull(newestResult);
        var expected = new[] { listings[3].Id, listings[1].Id, listings[2].Id, listings[0].Id };
        Assert.Equal(expected, defaultResult.Items.Select(item => item.Id));
        Assert.Equal(expected, newestResult.Items.Select(item => item.Id));
    }

    [Fact, Trait("Req", "REQ-SRCH-06")]
    public async Task SearchListings_SortsByPriceInBothDirectionsWithStableTieBreak()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var timestamp = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var listings = new[]
        {
            CreateListing(1, seller.Id, 20m, timestamp),
            CreateListing(2, seller.Id, 10m, timestamp.AddMinutes(-1)),
            CreateListing(3, seller.Id, 10m, timestamp),
            CreateListing(4, seller.Id, 20m, timestamp.AddMinutes(1)),
            CreateListing(5, seller.Id, 10m, timestamp)
        };
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();
        using var ascendingResponse = await client.GetAsync($"{Route}?sort=price_asc");
        using var descendingResponse = await client.GetAsync($"{Route}?sort=price_desc");

        Assert.Equal(HttpStatusCode.OK, ascendingResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, descendingResponse.StatusCode);
        var ascending = await ascendingResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        var descending = await descendingResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(ascending);
        Assert.NotNull(descending);
        Assert.Equal(
            new[] { listings[2].Id, listings[4].Id, listings[1].Id, listings[3].Id, listings[0].Id },
            ascending.Items.Select(item => item.Id));
        Assert.Equal(
            new[] { listings[3].Id, listings[0].Id, listings[2].Id, listings[4].Id, listings[1].Id },
            descending.Items.Select(item => item.Id));
    }

    [Fact, Trait("Req", "REQ-SRCH-06")]
    public async Task SearchListings_SortsFilteredResultsBeforePaging()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var listings = new[]
        {
            CreateListing(1, seller.Id, 30m, DateTimeOffset.UtcNow, category: "Sport"),
            CreateListing(2, seller.Id, 10m, DateTimeOffset.UtcNow, category: "Sport"),
            CreateListing(3, seller.Id, 20m, DateTimeOffset.UtcNow, category: "Sport"),
            CreateListing(4, seller.Id, 1m, DateTimeOffset.UtcNow, category: "Home")
        };
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync(
            $"{Route}?q=bicycle&category=sport&sort=PRICE_ASC&page=2&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(listings[2].Id, Assert.Single(result.Items).Id);
    }

    [Fact, Trait("Req", "REQ-SRCH-06")]
    public async Task SearchListings_UnknownSortValueReturns400()
    {
        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?sort=popular");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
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
        DateTimeOffset createdAt,
        string category = "Sport") =>
        new()
        {
            Id = Guid.Parse($"00000000-0000-0000-0000-{id:D12}"),
            Title = $"Bicycle {id}",
            Description = "A bicycle for city rides",
            Price = price,
            Category = category,
            Location = "Wien",
            Condition = "Gebraucht",
            CreatedAt = createdAt,
            SellerId = sellerId
        };
}
