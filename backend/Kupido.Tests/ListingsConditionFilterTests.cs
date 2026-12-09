using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

public sealed class ListingsConditionFilterTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-SRCH-05")]
    public async Task SearchListings_FiltersExactConditionIgnoringCase()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var matching = CreateListing(1, seller.Id, "Gebraucht");
        var differentCase = CreateListing(2, seller.Id, "gebraucht");
        var extendedCondition = CreateListing(3, seller.Id, "Gebraucht - sehr gut");
        var differentCondition = CreateListing(4, seller.Id, "Neu");
        await SeedListingsAsync(matching, differentCase, extendedCondition, differentCondition);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?condition=GEBRAUCHT");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(
            new[] { matching.Id, differentCase.Id },
            result.Items.Select(item => item.Id));
    }

    [Fact, Trait("Req", "REQ-SRCH-05")]
    public async Task SearchListings_EmptyConditionDoesNotFilterResults()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        await SeedListingsAsync(
            CreateListing(1, seller.Id, "Gebraucht"),
            CreateListing(2, seller.Id, "Neu"));

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?condition=%20%20");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
    }

    [Fact, Trait("Req", "REQ-SRCH-05")]
    public async Task SearchListings_AppliesConditionWithOtherFiltersBeforePaging()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var matchingListings = new[]
        {
            CreateListing(1, seller.Id, "Gebraucht", 20m, "Sport", "Wien"),
            CreateListing(2, seller.Id, "Gebraucht", 30m, "Sport", "Wien"),
            CreateListing(3, seller.Id, "Gebraucht", 40m, "Sport", "Wien")
        };
        var wrongCondition = CreateListing(4, seller.Id, "Neu", 30m, "Sport", "Wien");
        var wrongLocation = CreateListing(5, seller.Id, "Gebraucht", 30m, "Sport", "Graz");
        await SeedListingsAsync([.. matchingListings, wrongCondition, wrongLocation]);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync(
            $"{Route}?q=bicycle&category=sport&minPrice=20&maxPrice=40&location=wien&condition=gebraucht&page=2&pageSize=1");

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
        string condition,
        decimal price = 10m,
        string category = "Sport",
        string location = "Wien") =>
        new()
        {
            Id = Guid.Parse($"00000000-0000-0000-0000-{id:D12}"),
            Title = $"Bicycle {id}",
            Description = "Red bicycle",
            Price = price,
            Category = category,
            Location = location,
            Condition = condition,
            CreatedAt = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero),
            SellerId = sellerId
        };
}
