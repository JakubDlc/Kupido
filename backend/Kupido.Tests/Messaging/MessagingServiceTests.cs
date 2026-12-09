using Kupido.Api.Entities;
using Kupido.Api.Repositories;
using Kupido.Api.Services;

namespace Kupido.Tests.Messaging;

/// <summary>Unit-Tests für die Regeln in <see cref="MessagingService"/> (REQ-MSG-01), ohne Datenbank.</summary>
public sealed class MessagingServiceTests
{
    private static readonly Guid Seller = Guid.NewGuid();
    private static readonly Guid Buyer = Guid.NewGuid();
    private static readonly Guid ListingId = Guid.NewGuid();
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 10, 0, 0, TimeSpan.Zero);

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_UnknownListing_ReturnsListingNotFoundAndStoresNothing()
    {
        var repository = new FakeConversationRepository();
        var service = CreateService(repository);

        var result = await service.SendToListingAsync(Buyer, Guid.NewGuid(), "Hallo");

        Assert.Equal(SendMessageStatus.ListingNotFound, result.Status);
        Assert.Null(result.Message);
        Assert.Empty(repository.Conversations);
        Assert.Empty(repository.Messages);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_SellerToOwnListing_ReturnsOwnListingAndStoresNothing()
    {
        var repository = new FakeConversationRepository();
        var service = CreateService(repository);

        var result = await service.SendToListingAsync(Seller, ListingId, "Hallo");

        Assert.Equal(SendMessageStatus.OwnListing, result.Status);
        Assert.Empty(repository.Conversations);
        Assert.Empty(repository.Messages);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_FirstMessage_CreatesConversationWithSellerFromListing()
    {
        var repository = new FakeConversationRepository();
        var service = CreateService(repository);

        var result = await service.SendToListingAsync(Buyer, ListingId, "  Hallo  ");

        Assert.Equal(SendMessageStatus.Success, result.Status);
        var conversation = Assert.Single(repository.Conversations);
        Assert.Equal(ListingId, conversation.ListingId);
        Assert.Equal(Buyer, conversation.BuyerId);
        Assert.Equal(Seller, conversation.SellerId);
        Assert.Equal(Now, conversation.CreatedAt);
        var message = Assert.Single(repository.Messages);
        Assert.Equal(conversation.Id, message.ConversationId);
        Assert.Equal("Hallo", message.Content);
        Assert.Equal(Now, message.SentAt);
        Assert.Equal(message.Id, result.Message!.Id);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToListing_ExistingConversation_ReusesIt()
    {
        var repository = new FakeConversationRepository();
        var existing = repository.AddConversation(Buyer);
        var service = CreateService(repository);

        var result = await service.SendToListingAsync(Buyer, ListingId, "Noch da?");

        Assert.Equal(existing.Id, result.Message!.ConversationId);
        Assert.Single(repository.Conversations);
        Assert.Equal(0, repository.AddOrGetExistingCalls);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToConversation_UnknownConversation_ReturnsConversationNotFound()
    {
        var service = CreateService(new FakeConversationRepository());

        var result = await service.SendToConversationAsync(Buyer, Guid.NewGuid(), "Hallo");

        Assert.Equal(SendMessageStatus.ConversationNotFound, result.Status);
    }

    [Fact, Trait("Req", "REQ-MSG-01")]
    public async Task SendToConversation_NotParticipant_ReturnsNotParticipantAndStoresNothing()
    {
        var repository = new FakeConversationRepository();
        var conversation = repository.AddConversation(Buyer);
        var service = CreateService(repository);

        var result = await service.SendToConversationAsync(Guid.NewGuid(), conversation.Id, "Hallo");

        Assert.Equal(SendMessageStatus.NotParticipant, result.Status);
        Assert.Empty(repository.Messages);
    }

    [Theory, Trait("Req", "REQ-MSG-01")]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SendToConversation_Participant_StoresMessage(bool asSeller)
    {
        var repository = new FakeConversationRepository();
        var conversation = repository.AddConversation(Buyer);
        var service = CreateService(repository);
        var sender = asSeller ? Seller : Buyer;

        var result = await service.SendToConversationAsync(sender, conversation.Id, "Antwort");

        Assert.Equal(SendMessageStatus.Success, result.Status);
        var message = Assert.Single(repository.Messages);
        Assert.Equal(sender, message.SenderId);
        Assert.Equal(conversation.Id, message.ConversationId);
    }

    private static MessagingService CreateService(FakeConversationRepository repository) =>
        new(repository, new FixedTimeProvider(Now));

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    /// <summary>Kennt genau ein Inserat (<see cref="ListingId"/>) mit Verkäufer <see cref="Seller"/>.</summary>
    private sealed class FakeConversationRepository : IConversationRepository
    {
        public List<Conversation> Conversations { get; } = [];
        public List<Message> Messages { get; } = [];
        public int AddOrGetExistingCalls { get; private set; }

        public Conversation AddConversation(Guid buyerId)
        {
            var conversation = new Conversation
            {
                Id = Guid.NewGuid(), ListingId = ListingId, BuyerId = buyerId, SellerId = Seller, CreatedAt = Now,
            };
            Conversations.Add(conversation);
            return conversation;
        }

        public Task<Guid?> GetListingSellerIdAsync(Guid listingId, CancellationToken cancellationToken) =>
            Task.FromResult(listingId == ListingId ? Seller : (Guid?)null);

        public Task<Conversation?> FindAsync(Guid listingId, Guid buyerId, CancellationToken cancellationToken) =>
            Task.FromResult(Conversations.SingleOrDefault(c => c.ListingId == listingId && c.BuyerId == buyerId));

        public Task<Conversation?> GetByIdAsync(Guid conversationId, CancellationToken cancellationToken) =>
            Task.FromResult(Conversations.SingleOrDefault(c => c.Id == conversationId));

        public Task<Conversation> AddOrGetExistingAsync(Conversation conversation, CancellationToken cancellationToken)
        {
            AddOrGetExistingCalls++;
            Conversations.Add(conversation);
            return Task.FromResult(conversation);
        }

        public Task AddMessageAsync(Message message, CancellationToken cancellationToken)
        {
            Messages.Add(message);
            return Task.CompletedTask;
        }

        /// <summary>Vorgegebene Posteingangszeilen; die Abfrage selbst testen die Integrationstests.</summary>
        public List<InboxEntry> InboxEntries { get; } = [];

        public Task<(IReadOnlyList<InboxEntry> Items, int TotalCount)> GetInboxPageAsync(
            Guid userId, int page, int pageSize, CancellationToken cancellationToken) =>
            Task.FromResult<(IReadOnlyList<InboxEntry>, int)>((InboxEntries, InboxEntries.Count));
    }
}
