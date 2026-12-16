using Kupido.Api.Entities;

namespace Kupido.Api.Repositories;

public interface IConversationRepository
{
    /// <summary>Verkäufer des Inserats oder <c>null</c>, wenn es das Inserat nicht gibt.</summary>
    Task<Guid?> GetListingSellerIdAsync(Guid listingId, CancellationToken cancellationToken);

    Task<Conversation?> FindAsync(Guid listingId, Guid buyerId, CancellationToken cancellationToken);

    Task<Conversation?> GetByIdAsync(Guid conversationId, CancellationToken cancellationToken);

    /// <summary>
    /// Speichert die neue Konversation. Hat eine gleichzeitige Anfrage für dasselbe Inserat und denselben
    /// Käufer schon eine angelegt, wird stattdessen diese zurückgegeben.
    /// </summary>
    Task<Conversation> AddOrGetExistingAsync(Conversation conversation, CancellationToken cancellationToken);

    Task AddMessageAsync(Message message, CancellationToken cancellationToken);

    /// <summary>Konversationen, an denen der Benutzer beteiligt ist, neueste letzte Nachricht zuerst (REQ-MSG-02).</summary>
    Task<(IReadOnlyList<InboxEntry> Items, int TotalCount)> GetInboxPageAsync(
        Guid userId, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Anzahl der Konversationen des Benutzers mit ungelesenen Nachrichten des Gegenübers (REQ-MSG-03).</summary>
    Task<int> CountUnreadConversationsAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Konversation mit Inserat, beiden Beteiligten und allen Nachrichten (nur lesend).</summary>
    Task<Conversation?> GetWithMessagesAsync(Guid conversationId, CancellationToken cancellationToken);

    /// <summary>Markiert alle ungelesenen Nachrichten des Gegenübers von <paramref name="readerId"/> als gelesen.</summary>
    Task MarkAsReadAsync(Guid conversationId, Guid readerId, DateTimeOffset readAt, CancellationToken cancellationToken);
}
