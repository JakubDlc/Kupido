using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

public sealed class ListingsSearchTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";

    [Fact, Trait("Req", "REQ-SEARCH-001")]
    public async Task SearchListings_MatchesTitleAndDescriptionIgnoringCase()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var titleMatch = CreateListing(
            1,
            seller.Id,
            "Red Bicycle",
            "Ready for the city",
            new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero));
        var descriptionMatch = CreateListing(
            2,
            seller.Id,
            "Desk Lamp",
            "Bright AMBER light",
            new DateTimeOffset(2025, 1, 1, 11, 0, 0, TimeSpan.Zero));
        var unrelated = CreateListing(
            3,
            seller.Id,
            "Coffee Table",
            "Solid oak",
            new DateTimeOffset(2025, 1, 1, 10, 0, 0, TimeSpan.Zero));
        await SeedListingsAsync(titleMatch, descriptionMatch, unrelated);

        using var client = Factory.CreateClient();

        using var titleResponse = await client.GetAsync($"{Route}?q=bIcYcLe");
        Assert.Equal(HttpStatusCode.OK, titleResponse.StatusCode);
        var titleResult = await titleResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(titleResult);
        Assert.Equal(new[] { titleMatch.Id }, titleResult.Items.Select(item => item.Id));

        using var descriptionResponse = await client.GetAsync($"{Route}?q=aMbEr");
        Assert.Equal(HttpStatusCode.OK, descriptionResponse.StatusCode);
        var descriptionResult = await descriptionResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(descriptionResult);
        Assert.Equal(new[] { descriptionMatch.Id }, descriptionResult.Items.Select(item => item.Id));
    }

    [Fact, Trait("Req", "REQ-SEARCH-001")]
    public async Task SearchListings_UsesDefaultPagingAndNewestFirstOrdering()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var createdAt = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var listings = Enumerable.Range(1, 23)
            .Select(index => CreateListing(
                index,
                seller.Id,
                $"Paging item {index}",
                "Searchable",
                createdAt.AddMinutes(index)))
            .ToArray();
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();
        using var response = await client.GetAsync($"{Route}?q=searchable");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(result);
        Assert.Equal(1, result.Page);
        Assert.Equal(20, result.PageSize);
        Assert.Equal(23, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(20, result.Items.Count);
        Assert.Equal(listings[^1].Id, result.Items[0].Id);
        Assert.Equal(listings[^2].Id, result.Items[1].Id);
    }

    [Fact, Trait("Req", "REQ-SEARCH-001")]
    public async Task SearchListings_UsesRequestedPageAndMaximumPageSize()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var createdAt = new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var listings = Enumerable.Range(1, 53)
            .Select(index => CreateListing(
                index,
                seller.Id,
                $"Bulk item {index}",
                "Searchable",
                createdAt))
            .ToArray();
        await SeedListingsAsync(listings);

        using var client = Factory.CreateClient();
        using var firstResponse = await client.GetAsync($"{Route}?q=searchable&page=1&pageSize=50");
        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        var firstPage = await firstResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(firstPage);
        Assert.Equal(1, firstPage.Page);
        Assert.Equal(50, firstPage.PageSize);
        Assert.Equal(53, firstPage.TotalCount);
        Assert.Equal(2, firstPage.TotalPages);
        Assert.Equal(50, firstPage.Items.Count);
        Assert.Equal(
            listings.Take(50).Select(listing => listing.Id),
            firstPage.Items.Select(listing => listing.Id));

        using var secondResponse = await client.GetAsync($"{Route}?q=searchable&page=2&pageSize=50");
        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);
        var secondPage = await secondResponse.Content.ReadFromJsonAsync<SearchListingsPayload>();
        Assert.NotNull(secondPage);
        Assert.Equal(2, secondPage.Page);
        Assert.Equal(50, secondPage.PageSize);
        Assert.Equal(53, secondPage.TotalCount);
        Assert.Equal(2, secondPage.TotalPages);
        Assert.Equal(3, secondPage.Items.Count);
        Assert.Equal(
            listings.Skip(50).Select(listing => listing.Id),
            secondPage.Items.Select(listing => listing.Id));
    }

    [Theory, Trait("Req", "REQ-SEARCH-001")]
    [InlineData("page", "0")]
    [InlineData("page", "-1")]
    [InlineData("page", "not-a-number")]
    [InlineData("pageSize", "0")]
    [InlineData("pageSize", "51")]
    [InlineData("pageSize", "not-a-number")]
    public async Task SearchListings_InvalidPagingValues_Return400(string parameter, string value)
    {
        using var client = Factory.CreateClient();
        using var response = await client.GetAsync(
            $"{Route}?q=item&{parameter}={Uri.EscapeDataString(value)}");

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
        string title,
        string description,
        DateTimeOffset createdAt) =>
        new()
        {
            Id = Guid.Parse($"00000000-0000-0000-0000-{id:D12}"),
            Title = title,
            Description = description,
            Price = 10,
            Category = "Test",
            Location = "Wien",
            Condition = "Gebraucht",
            CreatedAt = createdAt,
            SellerId = sellerId
        };
}

public sealed record SearchListingsPayload(
    IReadOnlyList<ListingDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
