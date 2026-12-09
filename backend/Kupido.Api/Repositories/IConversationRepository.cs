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
}
