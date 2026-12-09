using System.ComponentModel.DataAnnotations;
using Kupido.Api.Entities;

namespace Kupido.Api.Dtos;

/// <summary>Text einer Nachricht (REQ-MSG-01). [Required] lehnt auch reine Leerzeichen ab.</summary>
public sealed class SendMessageRequest
{
    [Required, MaxLength(Message.MaxContentLength)]
    public string? Content { get; init; }
}
