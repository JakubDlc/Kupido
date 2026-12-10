namespace Kupido.Api.Entities;

public sealed class Listing
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Category { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Condition { get; set; } = string.Empty;

    public List<string> ImageUrls { get; set; } = [];

    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>Vom Besitzer als verkauft markiert (REQ-INS-03); das Inserat bleibt gespeichert.</summary>
    public bool IsSold { get; set; }

    /// <summary>Benutzer, der das Inserat angelegt hat (REQ-INS-01).</summary>
    public Guid SellerId { get; set; }

    public User? Seller { get; set; }
}
