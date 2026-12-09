namespace Kupido.Api.Repositories;

/// <summary>Eine Zeile des Posteingangs aus Sicht eines Benutzers, in einer Abfrage ermittelt (REQ-MSG-02).</summary>
public sealed record InboxEntry(
    Guid ConversationId,
    Guid ListingId,
    string ListingTitle,
    Guid OtherParticipantId,
    string OtherParticipantName,
    string LastMessageContent,
    DateTimeOffset LastMessageAt,
    bool HasUnread);
