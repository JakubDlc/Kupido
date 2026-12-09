using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Dtos;
using Kupido.Tests.Infrastructure;

namespace Kupido.Tests;

public sealed class UserProfileApiTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    [Fact, Trait("Req", "REQ-USR-01")]
    public async Task GetAndUpdateOwnProfile_PersistsValues()
    {
        var user = await Factory.CreateTestUserAsync("profile");
        using var client = Factory.CreateClientAsUser(user);

        var initial = await client.GetFromJsonAsync<UserProfileDto>("/api/users/me");
        Assert.NotNull(initial);
        Assert.Equal(user.Id, initial.Id);

        using var update = await client.PutAsJsonAsync("/api/users/me", new { name = "  Anna Muster  ", location = " Wien ", phone = "+43 1-234/56" });
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var saved = await update.Content.ReadFromJsonAsync<UserProfileDto>();
        Assert.Equal("Anna Muster", saved?.Name);
        Assert.Equal("Wien", saved?.Location);

        var reread = await client.GetFromJsonAsync<UserProfileDto>("/api/users/me");
        Assert.Equal("Anna Muster", reread?.Name);
    }

    [Fact, Trait("Req", "REQ-USR-01")]
    public async Task UpdateProfile_InvalidFields_ReturnsValidationProblemDetails()
    {
        var user = await Factory.CreateTestUserAsync("validation");
        using var client = Factory.CreateClientAsUser(user);

        using var response = await client.PutAsJsonAsync("/api/users/me", new { name = "x", location = "", phone = "abc" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact, Trait("Req", "REQ-USR-01")]
    public async Task ProfileWithUnknownTokenUser_Returns404()
    {
        using var client = Factory.CreateClientAsUser(TestUser.Create("unknown"));

        using var response = await client.GetAsync("/api/users/me");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-USR-02")]
    public async Task GetMine_ReturnsOnlyOwnListingsIncludingSold()
    {
        var owner = await Factory.CreateTestUserAsync("owner");
        var other = await Factory.CreateTestUserAsync("other");
        using var ownerClient = Factory.CreateClientAsUser(owner);
        using var otherClient = Factory.CreateClientAsUser(other);
        await CreateListingAsync(ownerClient, "Eigener Artikel");
        var sold = await CreateListingAsync(ownerClient, "Verkauft");
        await ownerClient.PostAsync($"/api/listings/{sold.Id}/sold", null);
        await CreateListingAsync(otherClient, "Fremder Artikel");

        var page = await ownerClient.GetFromJsonAsync<PagedResult<ListingDto>>("/api/listings/mine?page=1&pageSize=20");

        Assert.NotNull(page);
        Assert.Equal(2, page.TotalCount);
        Assert.Equal(2, page.Items.Count);
        Assert.Contains(page.Items, item => item.IsSold && item.Title == "Verkauft");
        Assert.DoesNotContain(page.Items, item => item.Title == "Fremder Artikel");
    }

    private static async Task<ListingDto> CreateListingAsync(HttpClient client, string title)
    {
        using var response = await client.PostAsJsonAsync("/api/listings", new
        {
            title, description = "Beschreibung", price = 10m, category = "Sonstiges",
            location = "Wien", condition = "Gebraucht", imageUrls = Array.Empty<string>()
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ListingDto>())!;
    }
}
