using Kupido.Api.Data;
using Kupido.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Kupido.Api.Repositories;

public sealed class ConversationRepository(KupidoDbContext context) : IConversationRepository
{
    public async Task<Guid?> GetListingSellerIdAsync(Guid listingId, CancellationToken cancellationToken) =>
        await context.Listings
            .Where(listing => listing.Id == listingId)
            .Select(listing => (Guid?)listing.SellerId)
            .SingleOrDefaultAsync(cancellationToken);

    public Task<Conversation?> FindAsync(Guid listingId, Guid buyerId, CancellationToken cancellationToken) =>
        context.Conversations.SingleOrDefaultAsync(
            conversation => conversation.ListingId == listingId && conversation.BuyerId == buyerId,
            cancellationToken);

    public Task<Conversation?> GetByIdAsync(Guid conversationId, CancellationToken cancellationToken) =>
        context.Conversations.SingleOrDefaultAsync(conversation => conversation.Id == conversationId, cancellationToken);

    public async Task<Conversation> AddOrGetExistingAsync(Conversation conversation, CancellationToken cancellationToken)
    {
        context.Conversations.Add(conversation);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return conversation;
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Gleichzeitige erste Nachricht desselben Käufers: bestehende Konversation verwenden.
            context.Entry(conversation).State = EntityState.Detached;
            return await FindAsync(conversation.ListingId, conversation.BuyerId, cancellationToken)
                ?? throw new InvalidOperationException("Konversation nach Unique-Verletzung nicht gefunden.");
        }
    }

    public async Task AddMessageAsync(Message message, CancellationToken cancellationToken)
    {
        context.Messages.Add(message);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<InboxEntry> Items, int TotalCount)> GetInboxPageAsync(
        Guid userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var mine = context.Conversations
            .AsNoTracking()
            .Where(conversation => conversation.BuyerId == userId || conversation.SellerId == userId);

        var totalCount = await mine.CountAsync(cancellationToken);

        // Eine Abfrage pro Seite: letzte Nachricht und Ungelesen-Status per Unterabfrage, kein N+1.
        var items = await mine
            .Select(conversation => new
            {
                conversation.Id,
                conversation.ListingId,
                ListingTitle = conversation.Listing.Title,
                OtherParticipantId = conversation.BuyerId == userId ? conversation.SellerId : conversation.BuyerId,
                OtherParticipantName = conversation.BuyerId == userId ? conversation.Seller.Name : conversation.Buyer.Name,
                Last = conversation.Messages
                    .OrderByDescending(message => message.SentAt)
                    .ThenByDescending(message => message.Id)
                    .Select(message => new { message.Content, message.SentAt })
                    .First(),
                HasUnread = conversation.Messages.Any(message => message.SenderId != userId && message.ReadAt == null),
            })
            .OrderByDescending(row => row.Last.SentAt)
            .ThenBy(row => row.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items
            .Select(row => new InboxEntry(
                row.Id,
                row.ListingId,
                row.ListingTitle,
                row.OtherParticipantId,
                row.OtherParticipantName,
                row.Last.Content,
                row.Last.SentAt,
                row.HasUnread))
            .ToList(), totalCount);
    }

    public Task<int> CountUnreadConversationsAsync(Guid userId, CancellationToken cancellationToken) =>
        // Gleiche Bedingung wie HasUnread im Posteingang (REQ-MSG-02), damit Badge und Hervorhebung übereinstimmen.
        context.Conversations
            .Where(conversation => conversation.BuyerId == userId || conversation.SellerId == userId)
            .CountAsync(
                conversation => conversation.Messages.Any(message => message.SenderId != userId && message.ReadAt == null),
                cancellationToken);

    public Task<Conversation?> GetWithMessagesAsync(Guid conversationId, CancellationToken cancellationToken) =>
        context.Conversations
            .AsNoTracking()
            .Include(conversation => conversation.Listing)
            .Include(conversation => conversation.Buyer)
            .Include(conversation => conversation.Seller)
            .Include(conversation => conversation.Messages)
            .SingleOrDefaultAsync(conversation => conversation.Id == conversationId, cancellationToken);

    public Task MarkAsReadAsync(Guid conversationId, Guid readerId, DateTimeOffset readAt, CancellationToken cancellationToken) =>
        context.Messages
            .Where(message => message.ConversationId == conversationId
                && message.SenderId != readerId
                && message.ReadAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(message => message.ReadAt, readAt), cancellationToken);
}
