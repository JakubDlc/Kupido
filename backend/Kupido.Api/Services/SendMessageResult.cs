using Kupido.Api.Dtos;

namespace Kupido.Api.Services;

public enum SendMessageStatus
{
    Success,
    ListingNotFound,
    ConversationNotFound,
    /// <summary>Verkäufer schreibt an das eigene Inserat → 400.</summary>
    OwnListing,
    /// <summary>Absender ist weder Käufer noch Verkäufer der Konversation → 403.</summary>
    NotParticipant
}

/// <summary>Ergebnis beim Senden einer Nachricht (REQ-MSG-01).</summary>
public sealed record SendMessageResult(SendMessageStatus Status, MessageDto? Message = null);
