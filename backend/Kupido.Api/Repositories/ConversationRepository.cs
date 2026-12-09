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
}
