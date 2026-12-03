namespace Kupido.Api.Entities;

/// <summary>Ein gemerktes Inserat eines Benutzers (REQ-FAV-01). Schlüssel: (UserId, ListingId).</summary>
public sealed class Favorite
{
    public Guid UserId { get; set; }

    public Guid ListingId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public User User { get; set; } = null!;

    public Listing Listing { get; set; } = null!;
}
