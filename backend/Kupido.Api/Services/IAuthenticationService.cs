using Kupido.Api.DTOs;

namespace Kupido.Api.Services;

public interface IAuthenticationService
{
    Task<AuthUserDto> RegisterAsync(AuthCredentialsDto credentials, CancellationToken cancellationToken);
    Task<LoginResponseDto> LoginAsync(AuthCredentialsDto credentials, CancellationToken cancellationToken);
    Task<AuthUserDto?> GetUserAsync(Guid userId, CancellationToken cancellationToken);
}

public sealed class DuplicateEmailException : Exception;

public sealed class InvalidCredentialsException : Exception;

public sealed class MissingJwtKeyException : InvalidOperationException
{
    public MissingJwtKeyException() : base("JWT configuration is missing a signing key.") { }
}
