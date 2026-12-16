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

    // --- REQ-MSG-02: Posteingang und Öffnen ---

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task GetInbox_MapsEntriesWithPreviewAndDisplayName()
    {
        var repository = new FakeConversationRepository();
        var named = new InboxEntry(Guid.NewGuid(), ListingId, "Rad", Seller, "Sabine", new string('x', 150), Now, true);
        var unnamed = new InboxEntry(Guid.NewGuid(), ListingId, "Rad", Seller, "  ", "kurz", Now.AddMinutes(-1), false);
        repository.InboxEntries.AddRange([named, unnamed]);
        var service = CreateService(repository);

        var page = await service.GetInboxAsync(Buyer, page: 2, pageSize: 5);

        Assert.Equal(2, page.Page);
        Assert.Equal(5, page.PageSize);
        Assert.Equal(2, page.TotalCount);
        Assert.Equal(named.ConversationId, page.Items[0].Id);
        Assert.Equal(new string('x', MessagingService.PreviewLength), page.Items[0].LastMessagePreview);
        Assert.Equal("Sabine", page.Items[0].OtherParticipant.DisplayName);
        Assert.True(page.Items[0].HasUnread);
        Assert.Equal("kurz", page.Items[1].LastMessagePreview);
        Assert.Null(page.Items[1].OtherParticipant.DisplayName);
        Assert.False(page.Items[1].HasUnread);
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task OpenConversation_Unknown_ReturnsNotFoundAndMarksNothing()
    {
        var repository = new FakeConversationRepository();
        var service = CreateService(repository);

        var result = await service.OpenConversationAsync(Buyer, Guid.NewGuid());

        Assert.Equal(OpenConversationStatus.NotFound, result.Status);
        Assert.Empty(repository.MarkedAsRead);
    }

    [Fact, Trait("Req", "REQ-MSG-02")]
    public async Task OpenConversation_NotParticipant_ReturnsNotParticipantAndMarksNothing()
    {
        var repository = new FakeConversationRepository();
        var conversation = repository.AddConversation(Buyer);
        var service = CreateService(repository);

        var result = await service.OpenConversationAsync(Guid.NewGuid(), conversation.Id);

        Assert.Equal(OpenConversationStatus.NotParticipant, result.Status);
        Assert.Null(result.Conversation);
        Assert.Empty(repository.MarkedAsRead);
    }

    [Theory, Trait("Req", "REQ-MSG-02")]
    [InlineData(true)]
    [InlineData(false)]
    public async Task OpenConversation_Participant_MarksAsReadForReaderAndReturnsMessagesInOrder(bool asSeller)
    {
        var repository = new FakeConversationRepository();
        var conversation = repository.AddConversation(Buyer);
        conversation.Listing = new Listing { Id = ListingId, Title = "Rad", SellerId = Seller };
        conversation.Buyer = NewUser(Buyer, "Bernd");
        conversation.Seller = NewUser(Seller, "");
        var later = NewMessage(conversation.Id, Seller, Now.AddMinutes(1));
        var earlier = NewMessage(conversation.Id, Buyer, Now);
        conversation.Messages.AddRange([later, earlier]);
        var service = CreateService(repository);
        var reader = asSeller ? Seller : Buyer;

        var result = await service.OpenConversationAsync(reader, conversation.Id);

        Assert.Equal(OpenConversationStatus.Success, result.Status);
        Assert.Equal([(conversation.Id, reader, Now)], repository.MarkedAsRead);
        var detail = result.Conversation!;
        Assert.Equal("Rad", detail.ListingTitle);
        Assert.Equal([earlier.Id, later.Id], detail.Messages.Select(m => m.Id));
        Assert.Equal(asSeller ? Buyer : Seller, detail.OtherParticipant.Id);
        Assert.Equal(asSeller ? "Bernd" : null, detail.OtherParticipant.DisplayName);
    }

    private static User NewUser(Guid id, string name) =>
        new() { Id = id, Email = $"{id}@test", NormalizedEmail = $"{id}@TEST", PasswordHash = "x", Name = name };

    private static Message NewMessage(Guid conversationId, Guid senderId, DateTimeOffset sentAt) =>
        new() { Id = Guid.NewGuid(), ConversationId = conversationId, SenderId = senderId, Content = "Text", SentAt = sentAt };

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

        public List<(Guid ConversationId, Guid ReaderId, DateTimeOffset ReadAt)> MarkedAsRead { get; } = [];

        public Task<Conversation?> GetWithMessagesAsync(Guid conversationId, CancellationToken cancellationToken) =>
            GetByIdAsync(conversationId, cancellationToken);

        public Task MarkAsReadAsync(Guid conversationId, Guid readerId, DateTimeOffset readAt, CancellationToken cancellationToken)
        {
            MarkedAsRead.Add((conversationId, readerId, readAt));
            return Task.CompletedTask;
        }

        /// <summary>Vorgegebene Posteingangszeilen; die Abfrage selbst testen die Integrationstests.</summary>
        public List<InboxEntry> InboxEntries { get; } = [];

        public Task<(IReadOnlyList<InboxEntry> Items, int TotalCount)> GetInboxPageAsync(
            Guid userId, int page, int pageSize, CancellationToken cancellationToken) =>
            Task.FromResult<(IReadOnlyList<InboxEntry>, int)>((InboxEntries, InboxEntries.Count));

        /// <summary>Die Zählabfrage selbst testen die Integrationstests (REQ-MSG-03).</summary>
        public Task<int> CountUnreadConversationsAsync(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult(0);
    }
}
