using Kupido.Api.Dtos;
using Kupido.Api.Extensions;
using Kupido.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kupido.Api.Controllers;

/// <summary>Nachrichten senden (REQ-MSG-01).</summary>
[ApiController]
[Authorize]
public sealed class MessagesController(IMessagingService messaging) : ControllerBase
{
    /// <summary>Käufer schreibt dem Verkäufer eines Inserats.</summary>
    [HttpPost("api/listings/{listingId:guid}/messages")]
    [ProducesResponseType<MessageDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendToListing(
        Guid listingId, [FromBody] SendMessageRequest request, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await messaging.SendToListingAsync(userId, listingId, request.Content!, cancellationToken);
        return ToActionResult(result, listingId);
    }

    /// <summary>Käufer oder Verkäufer schreibt in eine bestehende Konversation.</summary>
    [HttpPost("api/conversations/{conversationId:guid}/messages")]
    [ProducesResponseType<MessageDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendToConversation(
        Guid conversationId, [FromBody] SendMessageRequest request, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await messaging.SendToConversationAsync(userId, conversationId, request.Content!, cancellationToken);
        return ToActionResult(result, conversationId);
    }

    private IActionResult ToActionResult(SendMessageResult result, Guid id) => result.Status switch
    {
        SendMessageStatus.Success => Created($"/api/conversations/{result.Message!.ConversationId}", result.Message),
        SendMessageStatus.ListingNotFound => Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Inserat nicht gefunden.",
            detail: $"Das Inserat {id} existiert nicht."),
        SendMessageStatus.OwnListing => Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Nachricht an eigenes Inserat.",
            detail: "Du kannst dir nicht selbst zu deinem eigenen Inserat schreiben."),
        SendMessageStatus.ConversationNotFound => Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Konversation nicht gefunden.",
            detail: $"Die Konversation {id} existiert nicht."),
        SendMessageStatus.NotParticipant => Problem(
            statusCode: StatusCodes.Status403Forbidden,
            title: "Keine Teilnahme an dieser Konversation.",
            detail: "Nur Käufer und Verkäufer können in dieser Konversation schreiben."),
        _ => throw new InvalidOperationException($"Unerwarteter Status {result.Status}."),
    };
}
