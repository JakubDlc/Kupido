namespace Kupido.Api.Dtos;

/// <summary>Das Gegenüber in einer Konversation. <c>DisplayName</c> ist <c>null</c>, solange der Name im Profil leer ist.</summary>
public sealed record ParticipantDto(Guid Id, string? DisplayName);

/// <summary>Eintrag im Posteingang (REQ-MSG-02).</summary>
public sealed record ConversationSummaryDto(
    Guid Id,
    Guid ListingId,
    string ListingTitle,
    ParticipantDto OtherParticipant,
    string LastMessagePreview,
    DateTimeOffset LastMessageAt,
    bool HasUnread);

/// <summary>Geöffnete Konversation mit allen Nachrichten, älteste zuerst (REQ-MSG-02).</summary>
public sealed record ConversationDetailDto(
    Guid Id,
    Guid ListingId,
    string ListingTitle,
    ParticipantDto OtherParticipant,
    IReadOnlyList<MessageDto> Messages);

/// <summary>Anzahl der Konversationen mit ungelesenen Nachrichten des Benutzers (REQ-MSG-03).</summary>
public sealed record UnreadCountDto(int Count);
