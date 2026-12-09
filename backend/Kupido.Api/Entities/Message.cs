namespace Kupido.Api.Entities;

/// <summary>Eine Textnachricht in einer <see cref="Conversation"/> (REQ-MSG-01).</summary>
public sealed class Message
{
    public Guid Id { get; set; }

    public Guid ConversationId { get; set; }

    public Guid SenderId { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTimeOffset SentAt { get; set; }

    public Conversation Conversation { get; set; } = null!;

    public User Sender { get; set; } = null!;
}
