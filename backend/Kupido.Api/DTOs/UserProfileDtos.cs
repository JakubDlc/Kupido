using System.ComponentModel.DataAnnotations;

namespace Kupido.Api.Dtos;

public sealed record UserProfileDto(Guid Id, string Email, string Name, string? Location, string? Phone);

public sealed class UpdateUserProfileRequest
{
    [Required, MinLength(2), MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [MaxLength(100)]
    public string? Location { get; init; }

    [MaxLength(30), RegularExpression(@"^[0-9+ /-]*$")]
    public string? Phone { get; init; }
}
