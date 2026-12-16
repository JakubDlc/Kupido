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

    /// <summary>Länge der Vorschau der letzten Nachricht im Posteingang.</summary>
    public const int PreviewLength = 100;

    public async Task<PagedResult<ConversationSummaryDto>> GetInboxAsync(
        Guid userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var (entries, totalCount) = await repository.GetInboxPageAsync(userId, page, pageSize, cancellationToken);

        var items = entries
            .Select(entry => new ConversationSummaryDto(
                entry.ConversationId,
                entry.ListingId,
                entry.ListingTitle,
                ToParticipant(entry.OtherParticipantId, entry.OtherParticipantName),
                Preview(entry.LastMessageContent),
                entry.LastMessageAt,
                entry.HasUnread))
            .ToList();

        return new PagedResult<ConversationSummaryDto>(items, page, pageSize, totalCount);
    }

    public async Task<UnreadCountDto> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default) =>
        new(await repository.CountUnreadConversationsAsync(userId, cancellationToken));

    public async Task<OpenConversationResult> OpenConversationAsync(
        Guid userId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        // 404 vor 403: erst Existenz, dann Teilnahme (siehe design.md).
        var conversation = await repository.GetWithMessagesAsync(conversationId, cancellationToken);
        if (conversation is null)
        {
            return new OpenConversationResult(OpenConversationStatus.NotFound);
        }

        if (!conversation.IsParticipant(userId))
        {
            return new OpenConversationResult(OpenConversationStatus.NotParticipant);
        }

        await repository.MarkAsReadAsync(conversationId, userId, clock.GetUtcNow(), cancellationToken);

        var other = conversation.BuyerId == userId ? conversation.Seller : conversation.Buyer;
        var messages = conversation.Messages
            .OrderBy(message => message.SentAt)
            .ThenBy(message => message.Id)
            .Select(ToDto)
            .ToList();

        return new OpenConversationResult(
            OpenConversationStatus.Success,
            new ConversationDetailDto(
                conversation.Id,
                conversation.ListingId,
                conversation.Listing.Title,
                ToParticipant(other.Id, other.Name),
                messages));
    }

    private static MessageDto ToDto(Message message) =>
        new(message.Id, message.ConversationId, message.SenderId, message.Content, message.SentAt);

    private static ParticipantDto ToParticipant(Guid id, string name) =>
        new(id, string.IsNullOrWhiteSpace(name) ? null : name);

    private static string Preview(string content) =>
        content.Length <= PreviewLength ? content : content[..PreviewLength];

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
            ToDto(message));
    }
}
