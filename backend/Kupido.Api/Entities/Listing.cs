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

    /// <summary>Besitzer des Inserats; nur er darf es bearbeiten (REQ-INS-02).</summary>
    public Guid? SellerId { get; set; }
}
