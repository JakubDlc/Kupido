using Kupido.Api.Dtos;

namespace Kupido.Api.Services;

public enum OpenConversationStatus
{
    Success,
    NotFound,
    /// <summary>Benutzer ist weder Käufer noch Verkäufer → 403.</summary>
    NotParticipant
}

/// <summary>Ergebnis beim Öffnen einer Konversation (REQ-MSG-02).</summary>
public sealed record OpenConversationResult(OpenConversationStatus Status, ConversationDetailDto? Conversation = null);
