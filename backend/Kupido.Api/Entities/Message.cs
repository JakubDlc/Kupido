namespace Kupido.Api.Entities;

/// <summary>Eine Textnachricht in einer <see cref="Conversation"/> (REQ-MSG-01).</summary>
public sealed class Message
{
    /// <summary>Höchstlänge einer Nachricht in Zeichen (REQ-MSG-01).</summary>
    public const int MaxContentLength = 2000;

    public Guid Id { get; set; }

    public Guid ConversationId { get; set; }

    public Guid SenderId { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTimeOffset SentAt { get; set; }

    /// <summary>Zeitpunkt, zu dem der Empfänger die Konversation geöffnet hat; <c>null</c> = ungelesen (REQ-MSG-02).</summary>
    public DateTimeOffset? ReadAt { get; set; }

    public Conversation Conversation { get; set; } = null!;

    public User Sender { get; set; } = null!;
}
