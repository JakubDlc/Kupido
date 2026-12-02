using System.ComponentModel.DataAnnotations;

namespace Kupido.Api.DTOs;

public sealed class AuthCredentialsDto
{
    [Required, EmailAddress, MaxLength(320)]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; init; } = string.Empty;
}

public sealed record AuthUserDto(Guid Id, string Email);

public sealed record LoginResponseDto(string Token, AuthUserDto User);
