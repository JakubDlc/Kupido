using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

public sealed class ListingsPagingTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-SRCH-07")]
    public async Task SearchListings_UsesDefaultPagingValues()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var createdAt = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var listings = Enumerable.Range(1, 23)
            .Select(index => CreateListing(
                index,
                seller.Id,
                10m,
                createdAt.AddMinutes(index)))
            .ToArray();
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync(Route);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(1, result.Page);
        Assert.Equal(20, result.PageSize);
        Assert.Equal(23, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(20, result.Items.Count);
    }

    [Fact, Trait("Req", "REQ-SRCH-07")]
    public async Task SearchListings_AppliesFiltersBeforePagingAndCounts()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var createdAt = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var listings = new[]
        {
            CreateListing(1, seller.Id, 20m, createdAt.AddMinutes(1)),
            CreateListing(2, seller.Id, 30m, createdAt.AddMinutes(2)),
            CreateListing(3, seller.Id, 40m, createdAt.AddMinutes(3)),
            CreateListing(4, seller.Id, 10m, createdAt.AddMinutes(4)),
            CreateListing(5, seller.Id, 30m, createdAt.AddMinutes(5), "Home")
        };
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync(
            $"{Route}?category=sport&minPrice=20&page=2&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(2, result.Page);
        Assert.Equal(1, result.PageSize);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(listings[1].Id, Assert.Single(result.Items).Id);
    }

    [Fact, Trait("Req", "REQ-SRCH-07")]
    public async Task SearchListings_AcceptsMaximumPageSize()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var createdAt = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var listings = Enumerable.Range(1, 53)
            .Select(index => CreateListing(
                index,
                seller.Id,
                10m,
                createdAt.AddMinutes(index)))
            .ToArray();
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?page=2&pageSize=50");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(2, result.Page);
        Assert.Equal(50, result.PageSize);
        Assert.Equal(53, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(3, result.Items.Count);
    }

    [Theory, Trait("Req", "REQ-SRCH-07")]
    [InlineData("page", "0")]
    [InlineData("page", "-1")]
    [InlineData("page", "not-a-number")]
    [InlineData("pageSize", "0")]
    [InlineData("pageSize", "51")]
    [InlineData("pageSize", "not-a-number")]
    public async Task SearchListings_InvalidPagingValuesReturn400(string parameter, string value)
    {
        using var client = Factory.CreateClient();
        using var response = await client.GetAsync(
            $"{Route}?{parameter}={Uri.EscapeDataString(value)}");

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
            Title = $"Paging bicycle {id}",
            Description = "A bicycle for city rides",
            Price = price,
            Category = category,
            Location = "Wien",
            Condition = "Gebraucht",
            CreatedAt = createdAt,
            SellerId = sellerId
        };
}
