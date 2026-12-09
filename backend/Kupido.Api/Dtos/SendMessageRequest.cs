using System.ComponentModel.DataAnnotations;

namespace Kupido.Api.Dtos;

/// <summary>Text einer Nachricht (REQ-MSG-01). [Required] lehnt auch reine Leerzeichen ab.</summary>
public sealed class SendMessageRequest
{
    [Required]
    public string? Content { get; init; }
}
