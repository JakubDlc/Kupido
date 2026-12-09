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

/// <summary>REQ-MSG-02: Posteingang, ungelesene Konversationen und Konversation öffnen.</summary>
public sealed class InboxTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string InboxUrl = "/api/conversations";
    private static readonly DateTimeOffset T0 = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    // --- Posteingang abrufen ---

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Inbox_ContainsConversationsAsBuyerAndAsSeller()
    {
        var a = await Factory.CreateTestUserAsync("a");
        var other = await Factory.CreateTestUserAsync("other");
        var asBuyer = await CreateConversationAsync(await CreateListingAsync(other), buyer: a, (a, T0));
        var asSeller = await CreateConversationAsync(await CreateListingAsync(a), buyer: other, (other, T0.AddMinutes(1)));
        using var client = Factory.CreateClientAsUser(a);

        var inbox = await GetInboxAsync(client);

        Assert.Equal(2, inbox.TotalCount);
        Assert.Equal(
            new[] { asBuyer.Id, asSeller.Id }.Order(),
            inbox.Items.Select(item => item.Id).Order());
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Inbox_DoesNotContainForeignConversations()
    {
        var a = await Factory.CreateTestUserAsync("a");
        var b = await Factory.CreateTestUserAsync("b");
        var c = await Factory.CreateTestUserAsync("c");
        await CreateConversationAsync(await CreateListingAsync(b), buyer: c, (c, T0));
        var own = await CreateConversationAsync(await CreateListingAsync(b), buyer: a, (a, T0));
        using var client = Factory.CreateClientAsUser(a);

        var inbox = await GetInboxAsync(client);

        var item = Assert.Single(inbox.Items);
        Assert.Equal(own.Id, item.Id);
        Assert.Equal(1, inbox.TotalCount);
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Inbox_SortedByLastMessageNewestFirst()
    {
        var a = await Factory.CreateTestUserAsync("a");
        var seller = await Factory.CreateTestUserAsync("seller");
        // X wurde früher begonnen, hat aber die neuere letzte Nachricht.
        var x = await CreateConversationAsync(await CreateListingAsync(seller), buyer: a,
            (a, T0), (seller, T0.AddHours(3)));
        var y = await CreateConversationAsync(await CreateListingAsync(seller), buyer: a,
            (a, T0.AddHours(1)), (seller, T0.AddHours(2)));
        using var client = Factory.CreateClientAsUser(a);

        var inbox = await GetInboxAsync(client);

        Assert.Equal([x.Id, y.Id], inbox.Items.Select(item => item.Id));
        Assert.Equal(T0.AddHours(3), inbox.Items[0].LastMessageAt);
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Inbox_WithoutLogin_Returns401()
    {
        using var client = Factory.CreateAnonymousClient();

        using var response = await client.GetAsync(InboxUrl);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Inbox_Page2WithPageSize2_ReturnsOldestOfThree()
    {
        var a = await Factory.CreateTestUserAsync("a");
        var seller = await Factory.CreateTestUserAsync("seller");
        var oldest = await CreateConversationAsync(await CreateListingAsync(seller), buyer: a, (a, T0));
        await CreateConversationAsync(await CreateListingAsync(seller), buyer: a, (a, T0.AddMinutes(1)));
        await CreateConversationAsync(await CreateListingAsync(seller), buyer: a, (a, T0.AddMinutes(2)));
        using var client = Factory.CreateClientAsUser(a);

        var page = await GetInboxAsync(client, "?page=2&pageSize=2");

        Assert.Equal(2, page.Page);
        Assert.Equal(2, page.PageSize);
        Assert.Equal(3, page.TotalCount);
        Assert.Equal(oldest.Id, Assert.Single(page.Items).Id);
    }

    [Theory, Trait("Req", "REQ-MSG-02")]
    [InlineData("?page=0")]
    [InlineData("?pageSize=0")]
    [InlineData("?pageSize=101")]
    public async Task Inbox_InvalidPaging_Returns400(string query)
    {
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("a"));

        using var response = await client.GetAsync(InboxUrl + query);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Inbox_Item_ShowsListingOtherParticipantAndPreview()
    {
        var buyer = await Factory.CreateTestUserAsync("buyer");
        var seller = await Factory.CreateTestUserAsync("seller");
        await SetNameAsync(seller, "Sabine Verkäuferin");
        var listing = await CreateListingAsync(seller, "Rennrad");
        var conversation = await CreateConversationAsync(listing, buyer, (buyer, T0), (seller, T0.AddMinutes(1)));
        await SetContentOfLastMessageAsync(conversation.Id, new string('x', 150));
        using var client = Factory.CreateClientAsUser(buyer);

        var item = Assert.Single((await GetInboxAsync(client)).Items);

        Assert.Equal(listing.Id, item.ListingId);
        Assert.Equal("Rennrad", item.ListingTitle);
        Assert.Equal(seller.Id, item.OtherParticipant.Id);
        Assert.Equal("Sabine Verkäuferin", item.OtherParticipant.DisplayName);
        Assert.Equal(new string('x', 100), item.LastMessagePreview);
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Inbox_OtherParticipantWithoutName_HasNullDisplayName()
    {
        var buyer = await Factory.CreateTestUserAsync("buyer");
        var seller = await Factory.CreateTestUserAsync("seller");
        await CreateConversationAsync(await CreateListingAsync(seller), buyer, (buyer, T0));
        using var client = Factory.CreateClientAsUser(buyer);

        var item = Assert.Single((await GetInboxAsync(client)).Items);

        Assert.Equal(seller.Id, item.OtherParticipant.Id);
        Assert.Null(item.OtherParticipant.DisplayName);
    }

    // --- Ungelesene Konversationen markieren ---

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Inbox_MessageFromOtherParty_IsUnreadForRecipient()
    {
        var buyer = await Factory.CreateTestUserAsync("buyer");
        var seller = await Factory.CreateTestUserAsync("seller");
        await CreateConversationAsync(await CreateListingAsync(seller), buyer, (buyer, T0));
        using var sellerClient = Factory.CreateClientAsUser(seller);

        var item = Assert.Single((await GetInboxAsync(sellerClient)).Items);

        Assert.True(item.HasUnread);
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Inbox_OwnMessage_IsNotUnreadForSender()
    {
        var buyer = await Factory.CreateTestUserAsync("buyer");
        var seller = await Factory.CreateTestUserAsync("seller");
        await CreateConversationAsync(await CreateListingAsync(seller), buyer, (buyer, T0));
        using var buyerClient = Factory.CreateClientAsUser(buyer);

        var item = Assert.Single((await GetInboxAsync(buyerClient)).Items);

        Assert.False(item.HasUnread);
    }

    // --- Konversation öffnen ---

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Open_AsRecipient_ReturnsMessagesChronologicallyAndMarksAsRead()
    {
        var buyer = await Factory.CreateTestUserAsync("buyer");
        var seller = await Factory.CreateTestUserAsync("seller");
        var listing = await CreateListingAsync(seller, "Rennrad");
        var conversation = await CreateConversationAsync(listing, buyer,
            (buyer, T0.AddMinutes(2)), (buyer, T0), (seller, T0.AddMinutes(1)));
        using var sellerClient = Factory.CreateClientAsUser(seller);

        var detail = await OpenAsync(sellerClient, conversation.Id);

        Assert.Equal(conversation.Id, detail.Id);
        Assert.Equal(listing.Id, detail.ListingId);
        Assert.Equal("Rennrad", detail.ListingTitle);
        Assert.Equal(buyer.Id, detail.OtherParticipant.Id);
        Assert.Equal([T0, T0.AddMinutes(1), T0.AddMinutes(2)], detail.Messages.Select(m => m.SentAt));
        Assert.False(Assert.Single((await GetInboxAsync(sellerClient)).Items).HasUnread);
        Assert.All(await GetMessagesAsync(conversation.Id, from: buyer), m => Assert.NotNull(m.ReadAt));
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Open_AgainBySellerAfterReply_KeepsReplyUnreadForBuyer()
    {
        var buyer = await Factory.CreateTestUserAsync("buyer");
        var seller = await Factory.CreateTestUserAsync("seller");
        var conversation = await CreateConversationAsync(await CreateListingAsync(seller), buyer, (buyer, T0));
        using var sellerClient = Factory.CreateClientAsUser(seller);
        await OpenAsync(sellerClient, conversation.Id);
        using (var reply = await sellerClient.PostAsJsonAsync(
                   $"/api/conversations/{conversation.Id}/messages", new { content = "Ja, noch da." }))
        {
            Assert.Equal(HttpStatusCode.Created, reply.StatusCode);
        }

        await OpenAsync(sellerClient, conversation.Id);

        using var buyerClient = Factory.CreateClientAsUser(buyer);
        Assert.True(Assert.Single((await GetInboxAsync(buyerClient)).Items).HasUnread);
        Assert.All(await GetMessagesAsync(conversation.Id, from: seller), m => Assert.Null(m.ReadAt));
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Open_ByOutsider_Returns403AndKeepsReadStatus()
    {
        var buyer = await Factory.CreateTestUserAsync("buyer");
        var seller = await Factory.CreateTestUserAsync("seller");
        var conversation = await CreateConversationAsync(await CreateListingAsync(seller), buyer, (buyer, T0));
        using var outsider = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("outsider"));

        using var response = await outsider.GetAsync($"{InboxUrl}/{conversation.Id}");

        await AssertProblemAsync(response, HttpStatusCode.Forbidden);
        Assert.All(await GetMessagesAsync(conversation.Id, from: buyer), m => Assert.Null(m.ReadAt));
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Open_UnknownConversation_Returns404ProblemDetails()
    {
        using var client = Factory.CreateClientAsUser(await Factory.CreateTestUserAsync("a"));

        using var response = await client.GetAsync($"{InboxUrl}/{Guid.NewGuid()}");

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task Open_WithoutLogin_Returns401AndKeepsReadStatus()
    {
        var buyer = await Factory.CreateTestUserAsync("buyer");
        var conversation = await CreateConversationAsync(
            await CreateListingAsync(await Factory.CreateTestUserAsync("seller")), buyer, (buyer, T0));
        using var client = Factory.CreateAnonymousClient();

        using var response = await client.GetAsync($"{InboxUrl}/{conversation.Id}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.All(await GetMessagesAsync(conversation.Id, from: buyer), m => Assert.Null(m.ReadAt));
    }

    // --- Hilfsmethoden ---

    private static async Task<ConversationDetailDto> OpenAsync(HttpClient client, Guid conversationId)
    {
        using var response = await client.GetAsync($"{InboxUrl}/{conversationId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ConversationDetailDto>())!;
    }

    private async Task<IReadOnlyList<Message>> GetMessagesAsync(Guid conversationId, TestUser from)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var messages = await db.Messages.AsNoTracking()
            .Where(m => m.ConversationId == conversationId && m.SenderId == from.Id)
            .ToListAsync();
        Assert.NotEmpty(messages);
        return messages;
    }

    private static async Task<PagedResult<ConversationSummaryDto>> GetInboxAsync(HttpClient client, string query = "")
    {
        using var response = await client.GetAsync(InboxUrl + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PagedResult<ConversationSummaryDto>>())!;
    }

    private async Task<Listing> CreateListingAsync(TestUser seller, string title = "Fahrrad")
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = "Gebraucht",
            Price = 100m,
            Category = "Sport",
            Location = "Wien",
            Condition = "Gebraucht",
            CreatedAt = T0,
            SellerId = seller.Id,
        };
        db.Listings.Add(listing);
        await db.SaveChangesAsync();
        return listing;
    }

    /// <summary>Legt eine Konversation mit den angegebenen Nachrichten (Absender, Zeitpunkt) an; alle ungelesen.</summary>
    private async Task<Conversation> CreateConversationAsync(
        Listing listing, TestUser buyer, params (TestUser Sender, DateTimeOffset SentAt)[] messages)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            ListingId = listing.Id,
            BuyerId = buyer.Id,
            SellerId = listing.SellerId,
            CreatedAt = messages[0].SentAt,
        };
        db.Conversations.Add(conversation);
        foreach (var (sender, sentAt) in messages)
        {
            db.Messages.Add(new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = conversation.Id,
                SenderId = sender.Id,
                Content = $"Nachricht von {sender.Email} um {sentAt:HH:mm}",
                SentAt = sentAt,
            });
        }

        await db.SaveChangesAsync();
        return conversation;
    }

    private async Task SetNameAsync(TestUser user, string name)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        await db.Users.Where(u => u.Id == user.Id).ExecuteUpdateAsync(set => set.SetProperty(u => u.Name, name));
    }

    private async Task SetContentOfLastMessageAsync(Guid conversationId, string content)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var last = await db.Messages.Where(m => m.ConversationId == conversationId).OrderByDescending(m => m.SentAt).FirstAsync();
        last.Content = content;
        await db.SaveChangesAsync();
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)expected, problem!.Status);
    }
}
