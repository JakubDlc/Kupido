namespace Kupido.Api.Services;

public enum ListingDeleteStatus
{
    Success,
    NotFound,
    Forbidden,
    HasConversations
}

/// <summary>Ergebnis eines Löschversuchs: gelöscht, nicht gefunden, fremdes Inserat oder Inserat mit Konversationen (REQ-INS-03).</summary>
public sealed record ListingDeleteResult(ListingDeleteStatus Status);
