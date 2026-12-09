using Kupido.Api.Dtos;
using Kupido.Api.Entities;
using Kupido.Api.Repositories;

namespace Kupido.Api.Services;

/// <summary>Nachrichten zwischen Käufer und Verkäufer (REQ-MSG-01).</summary>
public sealed class MessagingService(IConversationRepository repository, TimeProvider clock) : IMessagingService
{
    public async Task<SendMessageResult> SendToListingAsync(
        Guid senderId, Guid listingId, string content, CancellationToken cancellationToken = default)
    {
        var sellerId = await repository.GetListingSellerIdAsync(listingId, cancellationToken);
        if (sellerId is null)
        {
            return new SendMessageResult(SendMessageStatus.ListingNotFound);
        }

        if (sellerId == senderId)
        {
            return new SendMessageResult(SendMessageStatus.OwnListing);
        }

        var conversation = await repository.FindAsync(listingId, senderId, cancellationToken)
            ?? await repository.AddOrGetExistingAsync(
                new Conversation
                {
                    Id = Guid.NewGuid(),
                    ListingId = listingId,
                    BuyerId = senderId,
                    SellerId = sellerId.Value,
                    CreatedAt = clock.GetUtcNow(),
                },
                cancellationToken);

        return await AddMessageAsync(conversation, senderId, content, cancellationToken);
    }

    public async Task<SendMessageResult> SendToConversationAsync(
        Guid senderId, Guid conversationId, string content, CancellationToken cancellationToken = default)
    {
        var conversation = await repository.GetByIdAsync(conversationId, cancellationToken);
        if (conversation is null)
        {
            return new SendMessageResult(SendMessageStatus.ConversationNotFound);
        }

        if (!conversation.IsParticipant(senderId))
        {
            return new SendMessageResult(SendMessageStatus.NotParticipant);
        }

        return await AddMessageAsync(conversation, senderId, content, cancellationToken);
    }

    private async Task<SendMessageResult> AddMessageAsync(
        Conversation conversation, Guid senderId, string content, CancellationToken cancellationToken)
    {
        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversation.Id,
            SenderId = senderId,
            Content = content.Trim(),
            SentAt = clock.GetUtcNow(),
        };
        await repository.AddMessageAsync(message, cancellationToken);

        return new SendMessageResult(
            SendMessageStatus.Success,
            new MessageDto(message.Id, message.ConversationId, message.SenderId, message.Content, message.SentAt));
    }
}
