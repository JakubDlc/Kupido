using Kupido.Api.Dtos;

namespace Kupido.Api.Services;

public interface IMessagingService
{
    /// <summary>Schreibt dem Verkäufer eines Inserats; legt die Konversation des Käufers bei Bedarf an.</summary>
    Task<SendMessageResult> SendToListingAsync(
        Guid senderId, Guid listingId, string content, CancellationToken cancellationToken = default);

    /// <summary>Schreibt in eine bestehende Konversation; nur Käufer und Verkäufer dürfen das.</summary>
    Task<SendMessageResult> SendToConversationAsync(
        Guid senderId, Guid conversationId, string content, CancellationToken cancellationToken = default);

    /// <summary>Posteingang des Benutzers (REQ-MSG-02).</summary>
    Task<PagedResult<ConversationSummaryDto>> GetInboxAsync(
        Guid userId, int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Anzahl der Konversationen mit ungelesenen Nachrichten (REQ-MSG-03).</summary>
    Task<UnreadCountDto> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Öffnet eine Konversation und markiert die Nachrichten des Gegenübers als gelesen (REQ-MSG-02).</summary>
    Task<OpenConversationResult> OpenConversationAsync(
        Guid userId, Guid conversationId, CancellationToken cancellationToken = default);
}
