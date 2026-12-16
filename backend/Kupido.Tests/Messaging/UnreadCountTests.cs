using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests.Messaging;

/// <summary>REQ-MSG-03: Anzahl der Konversationen mit ungelesenen Nachrichten.</summary>
public sealed class UnreadCountTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    private const string UnreadCountUrl = "/api/conversations/unread-count";
    private static readonly DateTimeOffset T0 = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact, Trait("Req", "REQ-MSG-03")]
    public async Task UnreadCount_CountsConversationsNotMessages()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var buyer1 = await Factory.CreateTestUserAsync("buyer1");
        var buyer2 = await Factory.CreateTestUserAsync("buyer2");
        await CreateConversationAsync(await CreateListingAsync(seller), buyer1, (buyer1, T0), (buyer1, T0.AddMinutes(1)));
        await CreateConversationAsync(await CreateListingAsync(seller), buyer2, (buyer2, T0));
        using var client = Factory.CreateClientAsUser(seller);

        Assert.Equal(2, await GetCountAsync(client));
    }

    [Fact, Trait("Req", "REQ-MSG-03")]
    public async Task UnreadCount_IgnoresOwnMessagesAndForeignConversations()
    {
        var a = await Factory.CreateTestUserAsync("a");
        var b = await Factory.CreateTestUserAsync("b");
        var c = await Factory.CreateTestUserAsync("c");
        // A hat nur selbst geschrieben.
        await CreateConversationAsync(await CreateListingAsync(b), a, (a, T0));
        // B und C haben eine Konversation mit Ungelesenem, an der A nicht beteiligt ist.
        await CreateConversationAsync(await CreateListingAsync(b), c, (c, T0), (b, T0.AddMinutes(1)));
        using var client = Factory.CreateClientAsUser(a);

        Assert.Equal(0, await GetCountAsync(client));
    }

    [Fact, Trait("Req", "REQ-MSG-03")]
    public async Task UnreadCount_DropsAfterOpeningConversation()
    {
        var seller = await Factory.CreateTestUserAsync("seller");
        var buyer = await Factory.CreateTestUserAsync("buyer");
        var conversation = await CreateConversationAsync(await CreateListingAsync(seller), buyer, (buyer, T0));
        using var client = Factory.CreateClientAsUser(seller);
        Assert.Equal(1, await GetCountAsync(client));

        using var open = await client.GetAsync($"/api/conversations/{conversation.Id}");
        Assert.Equal(HttpStatusCode.OK, open.StatusCode);

        Assert.Equal(0, await GetCountAsync(client));
    }

    [Fact, Trait("Req", "REQ-MSG-03")]
    public async Task UnreadCount_WithoutLogin_Returns401()
    {
        using var client = Factory.CreateAnonymousClient();

        using var response = await client.GetAsync(UnreadCountUrl);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task<int> GetCountAsync(HttpClient client)
    {
        using var response = await client.GetAsync(UnreadCountUrl);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<UnreadCountDto>())!.Count;
    }

    private async Task<Listing> CreateListingAsync(TestUser seller)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            Title = "Fahrrad",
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

    /// <summary>Legt eine Konversation mit den angegebenen Nachrichten an; alle ungelesen.</summary>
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
                Content = $"Nachricht um {sentAt:HH:mm}",
                SentAt = sentAt,
            });
        }

        await db.SaveChangesAsync();
        return conversation;
    }
}
