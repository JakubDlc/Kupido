using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

public sealed class ListingsLocationFilterTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-SRCH-04")]
    public async Task SearchListings_FiltersFullOrPartialLocationIgnoringCase()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var matches = CreateListing(1, seller.Id, "Wien, Favoriten");
        var otherMatch = CreateListing(2, seller.Id, "Innere Stadt, Wien");
        var doesNotMatch = CreateListing(3, seller.Id, "Graz");
        await SeedListingsAsync(matches, otherMatch, doesNotMatch);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?location=wIeN");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(
            new[] { matches.Id, otherMatch.Id },
            result.Items.Select(item => item.Id));
    }

    [Fact, Trait("Req", "REQ-SRCH-04")]
    public async Task SearchListings_EmptyLocationDoesNotFilterResults()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        await SeedListingsAsync(
            CreateListing(1, seller.Id, "Wien"),
            CreateListing(2, seller.Id, "Graz"));

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?location=%20%20");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
    }

    [Fact, Trait("Req", "REQ-SRCH-04")]
    public async Task SearchListings_AppliesLocationWithOtherFiltersBeforePaging()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var matchingListings = new[]
        {
            CreateListing(1, seller.Id, "Wien Favoriten", 20m),
            CreateListing(2, seller.Id, "Wien 10", 30m),
            CreateListing(3, seller.Id, "Innere Stadt, Wien", 40m)
        };
        var otherLocation = CreateListing(4, seller.Id, "Graz", 30m);
        var wrongCategory = CreateListing(5, seller.Id, "Wien", 30m, category: "Home");
        await SeedListingsAsync([.. matchingListings, otherLocation, wrongCategory]);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync(
            $"{Route}?q=bicycle&category=sport&minPrice=20&maxPrice=40&location=wien&page=2&pageSize=1");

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
        string location,
        decimal price = 10m,
        string category = "Sport") =>
        new()
        {
            Id = Guid.Parse($"00000000-0000-0000-0000-{id:D12}"),
            Title = $"Bicycle {id}",
            Description = "Red bicycle",
            Price = price,
            Category = category,
            Location = location,
            Condition = "Gebraucht",
            CreatedAt = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero),
            SellerId = sellerId
        };
}
