using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

/// <summary>
/// REQ-INS-05: Bilder per API hochladen, entfernen und beim Löschen des Inserats mitlöschen.
/// </summary>
public sealed class ListingsImageTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string Route = "/api/listings";
    private const int MaxImageBytes = 5 * 1024 * 1024;

    private static readonly byte[] JpegBytes =
        [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, (byte)'J', (byte)'F', (byte)'I', (byte)'F', 0x00, 0x01, 0x01, 0x00];
    private static readonly byte[] PngBytes =
        [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D];
    private static readonly byte[] WebPBytes =
        [(byte)'R', (byte)'I', (byte)'F', (byte)'F', 0x24, 0x00, 0x00, 0x00, (byte)'W', (byte)'E', (byte)'B', (byte)'P', (byte)'V', (byte)'P', (byte)'8', (byte)' '];

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task UploadImage_AsOwner_AddsUrlToImageUrlsAndServesFile()
    {
        using var client = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(client);

        using var response = await UploadAsync(client, listing.Id, JpegBytes, "originalname.jpg", "image/jpeg");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<ListingDto>();
        Assert.NotNull(updated);
        var imageUrl = Assert.Single(updated.ImageUrls);
        Assert.StartsWith("/api/images/", imageUrl);
        var fileName = imageUrl["/api/images/".Length..];
        Assert.Matches("^[0-9a-f]{32}\\.jpg$", fileName);
        Assert.DoesNotContain("originalname", fileName);
        Assert.Equal(imageUrl, Assert.Single((await GetStoredListingAsync(listing.Id)).ImageUrls));

        using var anonymous = Factory.CreateAnonymousClient();
        using var download = await anonymous.GetAsync(imageUrl);
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("image/jpeg", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal(JpegBytes, await download.Content.ReadAsByteArrayAsync());
    }

    [Theory, Trait("Req", "REQ-INS-05")]
    [InlineData("png", "logo.png", "image/png", "png")]
    [InlineData("webp", "foto.webp", "image/webp", "webp")]
    public async Task UploadImage_AllowedFormats_AreAcceptedAndServed(
        string kind, string fileName, string contentType, string extension)
    {
        var bytes = kind == "png" ? PngBytes : WebPBytes;
        using var client = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(client);

        using var response = await UploadAsync(client, listing.Id, bytes, fileName, contentType);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<ListingDto>();
        var imageUrl = Assert.Single(updated!.ImageUrls);
        Assert.EndsWith($".{extension}", imageUrl);

        using var anonymous = Factory.CreateAnonymousClient();
        using var download = await anonymous.GetAsync(imageUrl);
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal(bytes, await download.Content.ReadAsByteArrayAsync());
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task UploadImage_AsOtherUser_Returns403AndSavesNothing()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(ownerClient);
        using var otherClient = await ClientForNewUserAsync("other");

        using var response = await UploadAsync(otherClient, listing.Id, JpegBytes, "foto.jpg", "image/jpeg");

        await AssertProblemAsync(response, HttpStatusCode.Forbidden);
        Assert.Empty((await GetStoredListingAsync(listing.Id)).ImageUrls);
        Assert.Empty(GetStoredImageFiles());
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task UploadImage_WithoutLogin_Returns401AndSavesNothing()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(ownerClient);
        using var anonymous = Factory.CreateAnonymousClient();

        using var response = await UploadAsync(anonymous, listing.Id, JpegBytes, "foto.jpg", "image/jpeg");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Empty((await GetStoredListingAsync(listing.Id)).ImageUrls);
        Assert.Empty(GetStoredImageFiles());
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task UploadImage_UnknownListing_Returns404ProblemDetails()
    {
        using var client = await ClientForNewUserAsync("owner");

        using var response = await UploadAsync(client, Guid.NewGuid(), JpegBytes, "foto.jpg", "image/jpeg");

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
        Assert.Empty(GetStoredImageFiles());
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task UploadImage_TextFileRenamedToJpg_Returns400AndSavesNothing()
    {
        using var client = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(client);
        var text = "Das ist kein Bild"u8.ToArray();

        using var response = await UploadAsync(client, listing.Id, text, "fake.jpg", "image/jpeg");

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Empty((await GetStoredListingAsync(listing.Id)).ImageUrls);
        Assert.Empty(GetStoredImageFiles());
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task UploadImage_SvgRenamedToPng_Returns400AndSavesNothing()
    {
        using var client = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(client);
        var svg = "<svg xmlns=\"http://www.w3.org/2000/svg\"><script>alert(1)</script></svg>"u8.ToArray();

        using var response = await UploadAsync(client, listing.Id, svg, "logo.png", "image/png");

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Empty((await GetStoredListingAsync(listing.Id)).ImageUrls);
        Assert.Empty(GetStoredImageFiles());
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task UploadImage_LargerThanFiveMegabytes_Returns400AndSavesNothing()
    {
        using var client = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(client);
        var tooLarge = new byte[MaxImageBytes + 1];
        tooLarge[0] = 0xFF;
        tooLarge[1] = 0xD8;
        tooLarge[2] = 0xFF;

        using var response = await UploadAsync(client, listing.Id, tooLarge, "gross.jpg", "image/jpeg");

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Empty((await GetStoredListingAsync(listing.Id)).ImageUrls);
        Assert.Empty(GetStoredImageFiles());
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task UploadImage_SixthImage_Returns400AndSavesNothing()
    {
        using var client = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(client);
        for (var i = 0; i < 5; i++)
        {
            using var created = await UploadAsync(client, listing.Id, JpegBytes, $"foto-{i}.jpg", "image/jpeg");
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        }

        var filesAfterFive = GetStoredImageFiles().OrderBy(path => path).ToArray();
        Assert.Equal(5, filesAfterFive.Length);

        using var sixth = await UploadAsync(client, listing.Id, JpegBytes, "foto-6.jpg", "image/jpeg");

        await AssertProblemAsync(sixth, HttpStatusCode.BadRequest);
        Assert.Equal(5, (await GetStoredListingAsync(listing.Id)).ImageUrls.Count);
        Assert.Equal(filesAfterFive, GetStoredImageFiles().OrderBy(path => path).ToArray());
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task UploadImage_ExistingExternalImageUrl_KeepsItAndAppendsNewUrl()
    {
        using var client = await ClientForNewUserAsync("owner");
        const string externalUrl = "https://example.invalid/bestehend.jpg";
        var listing = await CreateListingAsync(client, [externalUrl]);

        using var response = await UploadAsync(client, listing.Id, JpegBytes, "foto.jpg", "image/jpeg");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<ListingDto>();
        Assert.NotNull(updated);
        Assert.Equal(2, updated.ImageUrls.Count);
        Assert.Equal(externalUrl, updated.ImageUrls[0]);
        Assert.StartsWith("/api/images/", updated.ImageUrls[1]);
        Assert.Contains(externalUrl, (await GetStoredListingAsync(listing.Id)).ImageUrls);
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task DeleteImage_AsOwner_RemovesUrlAndDeletesFile()
    {
        using var client = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(client);
        var imageUrl = await UploadAndGetImageUrlAsync(client, listing.Id);
        var imageId = ImageIdFromUrl(imageUrl);

        using var response = await client.DeleteAsync($"{Route}/{listing.Id}/images/{imageId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty((await GetStoredListingAsync(listing.Id)).ImageUrls);
        Assert.Empty(GetStoredImageFiles());
        await AssertImageNotAvailableAsync(imageUrl);
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task DeleteImage_AsOtherUser_Returns403AndKeepsImage()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(ownerClient);
        var imageUrl = await UploadAndGetImageUrlAsync(ownerClient, listing.Id);
        var imageId = ImageIdFromUrl(imageUrl);
        using var otherClient = await ClientForNewUserAsync("other");

        using var response = await otherClient.DeleteAsync($"{Route}/{listing.Id}/images/{imageId}");

        await AssertProblemAsync(response, HttpStatusCode.Forbidden);
        Assert.Equal(imageUrl, Assert.Single((await GetStoredListingAsync(listing.Id)).ImageUrls));
        Assert.Single(GetStoredImageFiles());
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task DeleteImage_WithoutLogin_Returns401AndKeepsImage()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(ownerClient);
        var imageUrl = await UploadAndGetImageUrlAsync(ownerClient, listing.Id);
        var imageId = ImageIdFromUrl(imageUrl);
        using var anonymous = Factory.CreateAnonymousClient();

        using var response = await anonymous.DeleteAsync($"{Route}/{listing.Id}/images/{imageId}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(imageUrl, Assert.Single((await GetStoredListingAsync(listing.Id)).ImageUrls));
        Assert.Single(GetStoredImageFiles());
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task DeleteImage_UnknownListingOrImage_Returns404ProblemDetails()
    {
        using var client = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(client);

        using var unknownListing = await client.DeleteAsync($"{Route}/{Guid.NewGuid()}/images/{Guid.NewGuid()}");
        await AssertProblemAsync(unknownListing, HttpStatusCode.NotFound);

        using var unknownImage = await client.DeleteAsync($"{Route}/{listing.Id}/images/{Guid.NewGuid()}");
        await AssertProblemAsync(unknownImage, HttpStatusCode.NotFound);
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task DeleteListing_WithUploadedImages_DeletesStoredFiles()
    {
        using var client = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(client, ["https://example.invalid/external.jpg"]);
        var firstUrl = await UploadAndGetImageUrlAsync(client, listing.Id);
        var secondUrl = await UploadAndGetImageUrlAsync(client, listing.Id);
        Assert.Equal(2, GetStoredImageFiles().Length);

        using var response = await client.DeleteAsync($"{Route}/{listing.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(GetStoredImageFiles());
        await AssertImageNotAvailableAsync(firstUrl);
        await AssertImageNotAvailableAsync(secondUrl);
    }

    [Fact, Trait("Req", "REQ-INS-05")]
    public async Task DeleteListing_WithConversation_KeepsUploadedImage()
    {
        using var ownerClient = await ClientForNewUserAsync("owner");
        var listing = await CreateListingAsync(ownerClient);
        var imageUrl = await UploadAndGetImageUrlAsync(ownerClient, listing.Id);
        using var buyerClient = await ClientForNewUserAsync("buyer");
        using var message = await buyerClient.PostAsJsonAsync(
            $"{Route}/{listing.Id}/messages", new { content = "Noch zu haben?" });
        Assert.Equal(HttpStatusCode.Created, message.StatusCode);

        using var response = await ownerClient.DeleteAsync($"{Route}/{listing.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Single(GetStoredImageFiles());
        using var anonymous = Factory.CreateAnonymousClient();
        using var download = await anonymous.GetAsync(imageUrl);
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
    }

    // --- Hilfsmethoden ---

    private async Task<HttpClient> ClientForNewUserAsync(string? label = null) =>
        Factory.CreateClientAsUser(await Factory.CreateTestUserAsync(label));

    private static async Task<ListingDto> CreateListingAsync(HttpClient client, IReadOnlyList<string>? imageUrls = null)
    {
        using var response = await client.PostAsJsonAsync(Route, new
        {
            title = "Fahrrad",
            description = "Gebrauchtes Stadtrad, kaum gefahren.",
            price = 149.90m,
            category = "Sport",
            location = "Wien",
            condition = "Gebraucht",
            imageUrls = imageUrls ?? []
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ListingDto>())!;
    }

    private static async Task<HttpResponseMessage> UploadAsync(
        HttpClient client, Guid listingId, byte[] content, string fileName, string contentType)
    {
        var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        form.Add(file, "file", fileName);
        var response = await client.PostAsync($"{Route}/{listingId}/images", form);
        form.Dispose();
        return response;
    }

    private async Task<string> UploadAndGetImageUrlAsync(HttpClient client, Guid listingId)
    {
        using var response = await UploadAsync(client, listingId, JpegBytes, "foto.jpg", "image/jpeg");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<ListingDto>();
        return updated!.ImageUrls[^1];
    }

    private static Guid ImageIdFromUrl(string imageUrl)
    {
        var fileName = imageUrl[(imageUrl.LastIndexOf('/') + 1)..];
        return Guid.ParseExact(Path.GetFileNameWithoutExtension(fileName), "N");
    }

    private string[] GetStoredImageFiles() =>
        Directory.Exists(Factory.ImageStoragePath) ? Directory.GetFiles(Factory.ImageStoragePath) : [];

    private async Task<Listing> GetStoredListingAsync(Guid id)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        return await db.Listings.AsNoTracking().SingleAsync(listing => listing.Id == id);
    }

    private async Task AssertImageNotAvailableAsync(string imageUrl)
    {
        using var anonymous = Factory.CreateAnonymousClient();
        using var download = await anonymous.GetAsync(imageUrl);
        Assert.Equal(HttpStatusCode.NotFound, download.StatusCode);
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)expected, problem!.Status);
    }
}
