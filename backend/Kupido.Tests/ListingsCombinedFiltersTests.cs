using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

public sealed class ListingsCombinedFiltersTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-SRCH-08")]
    public async Task SearchListings_AppliesAllFiltersTogetherBeforePaging()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var createdAt = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var listings = new[]
        {
            CreateListing(1, seller.Id, "Bicycle amber one", 20m, "Sport", "Wien, Favoriten", "Gebraucht", createdAt.AddMinutes(1)),
            CreateListing(2, seller.Id, "Bicycle amber two", 30m, "Sport", "Wien, Favoriten", "Gebraucht", createdAt.AddMinutes(2)),
            CreateListing(3, seller.Id, "Bicycle amber three", 40m, "Sport", "Wien, Favoriten", "Gebraucht", createdAt.AddMinutes(3)),
            CreateListing(4, seller.Id, "Lamp amber", 30m, "Sport", "Wien, Favoriten", "Gebraucht", createdAt.AddMinutes(4)),
            CreateListing(5, seller.Id, "Bicycle amber", 30m, "Home", "Wien, Favoriten", "Gebraucht", createdAt.AddMinutes(5)),
            CreateListing(6, seller.Id, "Bicycle amber", 30m, "Sport", "Graz", "Gebraucht", createdAt.AddMinutes(6)),
            CreateListing(7, seller.Id, "Bicycle amber", 30m, "Sport", "Wien, Favoriten", "Neu", createdAt.AddMinutes(7)),
            CreateListing(8, seller.Id, "Bicycle amber", 19m, "Sport", "Wien, Favoriten", "Gebraucht", createdAt.AddMinutes(8)),
            CreateListing(9, seller.Id, "Bicycle amber", 41m, "Sport", "Wien, Favoriten", "Gebraucht", createdAt.AddMinutes(9))
        };
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync(
            $"{Route}?q=bicycle&category=sport&location=wien&condition=gebraucht&minPrice=20&maxPrice=40&page=2&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(listings[1].Id, Assert.Single(result.Items).Id);
    }

    [Fact, Trait("Req", "REQ-SRCH-08")]
    public async Task SearchListings_AllowsPartialFilterCombinations()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        await SeedListingsAsync(
            CreateListing(1, seller.Id, "Bicycle amber", 20m, "Sport", "Wien", "Gebraucht", DateTimeOffset.UtcNow),
            CreateListing(2, seller.Id, "Bicycle blue", 30m, "Home", "Graz", "Neu", DateTimeOffset.UtcNow),
            CreateListing(3, seller.Id, "Lamp amber", 10m, "Sport", "Wien", "Gebraucht", DateTimeOffset.UtcNow));

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?q=bicycle&maxPrice=30");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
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
        string title,
        decimal price,
        string category,
        string location,
        string condition,
        DateTimeOffset createdAt) =>
        new()
        {
            Id = Guid.Parse($"00000000-0000-0000-0000-{id:D12}"),
            Title = title,
            Description = title.StartsWith("Bicycle", StringComparison.OrdinalIgnoreCase)
                ? "Amber bicycle for city rides"
                : "Amber desk lamp",
            Price = price,
            Category = category,
            Location = location,
            Condition = condition,
            CreatedAt = createdAt,
            SellerId = sellerId
        };
}
