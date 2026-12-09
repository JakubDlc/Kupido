namespace Kupido.Api.Entities;

/// <summary>
/// Konversation eines Käufers mit dem Verkäufer zu einem Inserat (REQ-MSG-01).
/// Genau eine pro (ListingId, BuyerId); SellerId wird beim Anlegen aus <see cref="Listing.SellerId"/> übernommen.
/// </summary>
public sealed class Conversation
{
    public Guid Id { get; set; }

    public Guid ListingId { get; set; }

    public Guid BuyerId { get; set; }

    public Guid SellerId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Listing Listing { get; set; } = null!;

    public User Buyer { get; set; } = null!;

    public User Seller { get; set; } = null!;

    public List<Message> Messages { get; set; } = [];

    public bool IsParticipant(Guid userId) => userId == BuyerId || userId == SellerId;
}
