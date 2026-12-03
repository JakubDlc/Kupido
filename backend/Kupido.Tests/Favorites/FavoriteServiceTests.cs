using Kupido.Api.Entities;
using Kupido.Api.Repositories;
using Kupido.Api.Services;

namespace Kupido.Tests.Favorites;

/// <summary>REQ-FAV-01: Unit-Tests für die Logik in <see cref="FavoriteService"/>.</summary>
public sealed class FavoriteServiceTests
{
    private static readonly Guid UserA = Guid.NewGuid();
    private static readonly Guid UserB = Guid.NewGuid();

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task AddAsync_UnknownListing_ReturnsListingNotFoundAndStoresNothing()
    {
        var repository = new FakeFavoriteRepository();
        var service = new FavoriteService(repository);

        var result = await service.AddAsync(UserA, Guid.NewGuid());

        Assert.Equal(FavoriteResult.ListingNotFound, result);
        Assert.Empty(repository.Favorites);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task AddAsync_Twice_StoresOneFavorite()
    {
        var listing = NewListing();
        var repository = new FakeFavoriteRepository(listing);
        var service = new FavoriteService(repository);

        Assert.Equal(FavoriteResult.Success, await service.AddAsync(UserA, listing.Id));
        Assert.Equal(FavoriteResult.Success, await service.AddAsync(UserA, listing.Id));

        Assert.Single(repository.Favorites);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task RemoveAsync_UnknownListing_ReturnsListingNotFound()
    {
        var service = new FavoriteService(new FakeFavoriteRepository());

        Assert.Equal(FavoriteResult.ListingNotFound, await service.RemoveAsync(UserA, Guid.NewGuid()));
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task RemoveAsync_RemovesOnlyFavoriteOfCallingUser()
    {
        var listing = NewListing();
        var repository = new FakeFavoriteRepository(listing);
        var service = new FavoriteService(repository);
        await service.AddAsync(UserA, listing.Id);
        await service.AddAsync(UserB, listing.Id);

        Assert.Equal(FavoriteResult.Success, await service.RemoveAsync(UserA, listing.Id));

        Assert.Equal(UserB, Assert.Single(repository.Favorites).UserId);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task GetPageAsync_MapsListingAndUsesFirstImageAsThumbnail()
    {
        var listing = NewListing();
        listing.ImageUrls = ["https://example.com/1.jpg", "https://example.com/2.jpg"];
        var repository = new FakeFavoriteRepository(listing);
        var service = new FavoriteService(repository);
        await service.AddAsync(UserA, listing.Id);

        var page = await service.GetPageAsync(UserA, page: 1, pageSize: 20);

        var item = Assert.Single(page.Items);
        Assert.Equal(listing.Id, item.ListingId);
        Assert.Equal(listing.Title, item.Title);
        Assert.Equal(listing.Price, item.Price);
        Assert.Equal("https://example.com/1.jpg", item.ThumbnailUrl);
        Assert.Equal(1, page.TotalCount);
    }

    [Fact, Trait("Req", "REQ-FAV-01")]
    public async Task GetPageAsync_ListingWithoutImages_HasNoThumbnail()
    {
        var listing = NewListing();
        var repository = new FakeFavoriteRepository(listing);
        var service = new FavoriteService(repository);
        await service.AddAsync(UserA, listing.Id);

        var page = await service.GetPageAsync(UserA, page: 1, pageSize: 20);

        Assert.Null(Assert.Single(page.Items).ThumbnailUrl);
    }

    private static Listing NewListing() => new()
    {
        Id = Guid.NewGuid(),
        Title = "Lampe",
        Price = 15m,
        CreatedAt = DateTimeOffset.UtcNow,
    };

    private sealed class FakeFavoriteRepository(params Listing[] listings) : IFavoriteRepository
    {
        public List<Favorite> Favorites { get; } = [];

        public Task<bool> ListingExistsAsync(Guid listingId, CancellationToken cancellationToken) =>
            Task.FromResult(listings.Any(listing => listing.Id == listingId));

        public Task AddIfMissingAsync(Favorite favorite, CancellationToken cancellationToken)
        {
            if (!Favorites.Any(f => f.UserId == favorite.UserId && f.ListingId == favorite.ListingId))
            {
                favorite.Listing = listings.Single(listing => listing.Id == favorite.ListingId);
                Favorites.Add(favorite);
            }

            return Task.CompletedTask;
        }

        public Task RemoveAsync(Guid userId, Guid listingId, CancellationToken cancellationToken)
        {
            Favorites.RemoveAll(f => f.UserId == userId && f.ListingId == listingId);
            return Task.CompletedTask;
        }

        public Task<(IReadOnlyList<Favorite> Items, int TotalCount)> GetPageAsync(
            Guid userId, int page, int pageSize, CancellationToken cancellationToken)
        {
            var own = Favorites.Where(f => f.UserId == userId).OrderByDescending(f => f.CreatedAt).ToList();
            IReadOnlyList<Favorite> items = own.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult((items, own.Count));
        }
    }
}
