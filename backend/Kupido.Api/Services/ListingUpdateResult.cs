using Kupido.Api.Dtos;

namespace Kupido.Api.Services;

public enum ListingUpdateStatus
{
    Success,
    NotFound,
    Forbidden
}

/// <summary>Ergebnis einer Bearbeitung: Erfolg mit aktualisiertem Inserat, nicht gefunden oder fremdes Inserat (REQ-INS-02).</summary>
public sealed record ListingUpdateResult(ListingUpdateStatus Status, ListingDto? Listing);
