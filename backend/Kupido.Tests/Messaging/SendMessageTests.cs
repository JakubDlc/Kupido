using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests.Messaging;

/// <summary>REQ-MSG-01: Verkäufer kontaktieren und in einer Konversation antworten.</summary>
public sealed class SendMessageTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const int MaxLength = 2000;

    // --- Verkäufer kontaktieren ---

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_FirstMessage_Returns201AndCreatesConversationWithSeller()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var buyer = await Factory.CreateTestUserAsync("buyer");
        var listing = await CreateListingAsync(seller);
        using var client = Factory.CreateClientAsUser(buyer);

        using var response = await client.PostAsJsonAsync(ListingMessagesUrl(listing.Id), Body("Ist das Rad noch da?"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var message = await response.Content.ReadFromJsonAsync<MessageDto>();
        Assert.NotNull(message);
        Assert.Equal(buyer.Id, message.SenderId);
        Assert.Equal("Ist das Rad noch da?", message.Content);
        Assert.Equal($"/api/conversations/{message.ConversationId}", response.Headers.Location?.ToString());

        var conversation = Assert.Single(await GetConversationsAsync());
        Assert.Equal(message.ConversationId, conversation.Id);
        Assert.Equal(listing.Id, conversation.ListingId);
        Assert.Equal(buyer.Id, conversation.BuyerId);
        Assert.Equal(seller.Id, conversation.SellerId);
        var stored = Assert.Single(conversation.Messages);
        Assert.Equal(message.Id, stored.Id);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_SecondMessageFromSameBuyer_AppendsToExistingConversation()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var listing = await CreateListingAsync(seller);
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));

        var first = await SendAsync(client, ListingMessagesUrl(listing.Id), "Erste Nachricht");
        var second = await SendAsync(client, ListingMessagesUrl(listing.Id), "Zweite Nachricht");

        Assert.Equal(first.ConversationId, second.ConversationId);
        var conversation = Assert.Single(await GetConversationsAsync());
        Assert.Equal(2, conversation.Messages.Count);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_DifferentBuyers_GetSeparateConversations()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var listing = await CreateListingAsync(seller);
        using var buyerA = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer-a"));
        using var buyerB = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer-b"));

        var fromA = await SendAsync(buyerA, ListingMessagesUrl(listing.Id), "Hallo von A");
        var fromB = await SendAsync(buyerB, ListingMessagesUrl(listing.Id), "Hallo von B");

        Assert.NotEqual(fromA.ConversationId, fromB.ConversationId);
        var conversations = await GetConversationsAsync();
        Assert.Equal(2, conversations.Count);
        Assert.All(conversations, conversation => Assert.Single(conversation.Messages));
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_UnknownListing_Returns404ProblemDetails()
    {
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));

        using var response = await client.PostAsJsonAsync(ListingMessagesUrl(Guid.NewGuid()), Body("Hallo"));

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
        Assert.Empty(await GetConversationsAsync());
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_SellerToOwnListing_Returns400AndCreatesNoConversation()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var listing = await CreateListingAsync(seller);
        using var client = Factory.CreateClientAsUser(seller);

        using var response = await client.PostAsJsonAsync(ListingMessagesUrl(listing.Id), Body("Selbstgespräch"));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Empty(await GetConversationsAsync());
    }

    // --- In bestehender Konversation antworten ---

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToConversation_SellerReplies_Returns201InSameConversation()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var listing = await CreateListingAsync(seller);
        using var buyerClient = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));
        var first = await SendAsync(buyerClient, ListingMessagesUrl(listing.Id), "Ist das Rad noch da?");
        using var sellerClient = Factory.CreateClientAsUser(seller);

        using var response = await sellerClient.PostAsJsonAsync(
            ConversationMessagesUrl(first.ConversationId), Body("Ja, noch verfügbar."));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var reply = await response.Content.ReadFromJsonAsync<MessageDto>();
        Assert.NotNull(reply);
        Assert.Equal(first.ConversationId, reply.ConversationId);
        Assert.Equal(seller.Id, reply.SenderId);
        var conversation = Assert.Single(await GetConversationsAsync());
        Assert.Equal(2, conversation.Messages.Count);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToConversation_BuyerWritesAgain_Returns201InSameConversation()
    {
        var listing = await CreateListingAsync(await Factory.CreateTestUserAsync("seller"));
        using var buyerClient = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));
        var first = await SendAsync(buyerClient, ListingMessagesUrl(listing.Id), "Hallo");

        var again = await SendAsync(buyerClient, ConversationMessagesUrl(first.ConversationId), "Noch eine Frage");

        Assert.Equal(first.ConversationId, again.ConversationId);
        Assert.Equal(2, Assert.Single(await GetConversationsAsync()).Messages.Count);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToConversation_Outsider_Returns403AndStoresNothing()
    {
        var listing = await CreateListingAsync(await Factory.CreateTestUserAsync("seller"));
        using var buyerClient = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));
        var first = await SendAsync(buyerClient, ListingMessagesUrl(listing.Id), "Hallo");
        using var outsider = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("outsider"));

        using var response = await outsider.PostAsJsonAsync(ConversationMessagesUrl(first.ConversationId), Body("Ich mische mit"));

        await AssertProblemAsync(response, HttpStatusCode.Forbidden);
        Assert.Single(Assert.Single(await GetConversationsAsync()).Messages);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToConversation_UnknownConversation_Returns404ProblemDetails()
    {
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));

        using var response = await client.PostAsJsonAsync(ConversationMessagesUrl(Guid.NewGuid()), Body("Hallo"));

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    // --- Gültige Nachricht und Login ---

    [Theory, Trait("Req", "REQ-MSG-01")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task SendToListing_EmptyContent_Returns400AndStoresNothing(string? content)
    {
        var listing = await CreateListingAsync(await Factory.CreateTestUserAsync("seller"));
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));

        using var response = await client.PostAsJsonAsync(ListingMessagesUrl(listing.Id), Body(content));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Empty(await GetConversationsAsync());
    }

    [Theory, Trait("Req", "REQ-MSG-01")]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SendToConversation_EmptyContent_Returns400AndStoresNothing(string content)
    {
        var listing = await CreateListingAsync(await Factory.CreateTestUserAsync("seller"));
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));
        var first = await SendAsync(client, ListingMessagesUrl(listing.Id), "Hallo");

        using var response = await client.PostAsJsonAsync(ConversationMessagesUrl(first.ConversationId), Body(content));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Single(Assert.Single(await GetConversationsAsync()).Messages);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_TooLongContent_Returns400AndStoresNothing()
    {
        var listing = await CreateListingAsync(await Factory.CreateTestUserAsync("seller"));
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));

        using var response = await client.PostAsJsonAsync(ListingMessagesUrl(listing.Id), Body(new string('a', MaxLength + 1)));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Empty(await GetConversationsAsync());
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToConversation_TooLongContent_Returns400AndStoresNothing()
    {
        var listing = await CreateListingAsync(await Factory.CreateTestUserAsync("seller"));
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));
        var first = await SendAsync(client, ListingMessagesUrl(listing.Id), "Hallo");

        using var response = await client.PostAsJsonAsync(
            ConversationMessagesUrl(first.ConversationId), Body(new string('a', MaxLength + 1)));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Single(Assert.Single(await GetConversationsAsync()).Messages);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendMessage_ExactlyMaxLength_IsStoredOnBothEndpoints()
    {
        var listing = await CreateListingAsync(await Factory.CreateTestUserAsync("seller"));
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));
        var longest = new string('a', MaxLength);

        var first = await SendAsync(client, ListingMessagesUrl(listing.Id), longest);
        await SendAsync(client, ConversationMessagesUrl(first.ConversationId), longest);

        var messages = Assert.Single(await GetConversationsAsync()).Messages;
        Assert.Equal(2, messages.Count);
        Assert.All(messages, message => Assert.Equal(MaxLength, message.Content.Length));
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_WithoutLogin_Returns401AndStoresNothing()
    {
        var listing = await CreateListingAsync(await Factory.CreateTestUserAsync("seller"));
        using var anonymous = Factory.CreateAnonymousClient();

        using var response = await anonymous.PostAsJsonAsync(ListingMessagesUrl(listing.Id), Body("Hallo"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Empty(await GetConversationsAsync());
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToConversation_WithoutLogin_Returns401AndStoresNothing()
    {
        var listing = await CreateListingAsync(await Factory.CreateTestUserAsync("seller"));
        using var buyerClient = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("buyer"));
        var first = await SendAsync(buyerClient, ListingMessagesUrl(listing.Id), "Hallo");
        using var anonymous = Factory.CreateAnonymousClient();

        using var response = await anonymous.PostAsJsonAsync(ConversationMessagesUrl(first.ConversationId), Body("Hallo"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Single(Assert.Single(await GetConversationsAsync()).Messages);
    }

    // --- Hilfsmethoden ---

    private static string ConversationMessagesUrl(Guid conversationId) => $"/api/conversations/{conversationId}/messages";

    private static string ListingMessagesUrl(Guid listingId) => $"/api/listings/{listingId}/messages";

    private static object Body(string? content) => new { content };

    private static async Task<MessageDto> SendAsync(HttpClient client, string url, string content)
    {
        using var response = await client.PostAsJsonAsync(url, Body(content));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!;
    }

    private async Task<Listing> CreateListingAsync(TestUser seller)
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            Title = "Fahrrad",
            Description = "Gebrauchtes Stadtrad",
            Price = 149.90m,
            Category = "Sport",
            Location = "Wien",
            Condition = "Gebraucht",
            CreatedAt = DateTimeOffset.UtcNow,
            SellerId = seller.Id,
        };
        db.Listings.Add(listing);
        await db.SaveChangesAsync();
        return listing;
    }

    private async Task<IReadOnlyList<Conversation>> GetConversationsAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        return await db.Conversations.AsNoTracking().Include(conversation => conversation.Messages).ToListAsync();
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)expected, problem!.Status);
    }
}
