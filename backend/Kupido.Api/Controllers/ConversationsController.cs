using System.ComponentModel.DataAnnotations;
using Kupido.Api.Dtos;
using Kupido.Api.Extensions;
using Kupido.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kupido.Api.Controllers;

/// <summary>Posteingang und Konversationen des angemeldeten Benutzers (REQ-MSG-02, REQ-MSG-03).</summary>
[ApiController]
[Authorize]
[Route("api/conversations")]
public sealed class ConversationsController(IMessagingService messaging) : ControllerBase
{
    public const int MaxPageSize = 100;

    [HttpGet]
    [ProducesResponseType<PagedResult<ConversationSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<ConversationSummaryDto>>> GetInbox(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, MaxPageSize)] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return Ok(await messaging.GetInboxAsync(userId, page, pageSize, cancellationToken));
    }

    /// <summary>Anzahl der Konversationen mit ungelesenen Nachrichten, ohne den Posteingang zu laden (REQ-MSG-03).</summary>
    [HttpGet("unread-count")]
    [ProducesResponseType<UnreadCountDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UnreadCountDto>> GetUnreadCount(CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return Ok(await messaging.GetUnreadCountAsync(userId, cancellationToken));
    }

    [HttpGet("{conversationId:guid}")]
    [ProducesResponseType<ConversationDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ConversationDetailDto>> Open(Guid conversationId, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await messaging.OpenConversationAsync(userId, conversationId, cancellationToken);
        return result.Status switch
        {
            OpenConversationStatus.Success => Ok(result.Conversation),
            OpenConversationStatus.NotParticipant => Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Keine Teilnahme an dieser Konversation.",
                detail: "Nur Käufer und Verkäufer können diese Konversation öffnen."),
            _ => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Konversation nicht gefunden.",
                detail: $"Die Konversation {conversationId} existiert nicht."),
        };
    }
}
