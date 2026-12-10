namespace Kupido.Api.Services;

public enum ListingDeleteStatus
{
    Success,
    NotFound,
    Forbidden
}

/// <summary>Ergebnis eines Löschversuchs: gelöscht, nicht gefunden oder fremdes Inserat (REQ-INS-03).</summary>
public sealed record ListingDeleteResult(ListingDeleteStatus Status);
