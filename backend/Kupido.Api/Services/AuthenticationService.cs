using BCrypt.Net;
using Kupido.Api.DTOs;
using Kupido.Api.Entities;
using Kupido.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Kupido.Api.Services;

public sealed class AuthenticationService(IUserRepository users, IJwtTokenService tokens) : IAuthenticationService
{
    public async Task<AuthUserDto> RegisterAsync(AuthCredentialsDto credentials, CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(credentials.Email);
        if (await users.FindByNormalizedEmailAsync(email, cancellationToken) is not null)
        {
            throw new DuplicateEmailException();
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = credentials.Email.Trim(),
            NormalizedEmail = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(credentials.Password),
            CreatedAtUtc = DateTime.UtcNow,
        };

        try
        {
            await users.AddAsync(user, cancellationToken);
            await users.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is not null)
        {
            throw new DuplicateEmailException();
        }

        return ToDto(user);
    }

    public async Task<LoginResponseDto> LoginAsync(AuthCredentialsDto credentials, CancellationToken cancellationToken)
    {
        var user = await users.FindByNormalizedEmailAsync(NormalizeEmail(credentials.Email), cancellationToken);
        if (user is null)
        {
            throw new InvalidCredentialsException();
        }

        if (!BCrypt.Net.BCrypt.Verify(credentials.Password, user.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        return new LoginResponseDto(tokens.CreateToken(user), ToDto(user));
    }

    public async Task<AuthUserDto?> GetUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(userId, cancellationToken);
        return user is null ? null : ToDto(user);
    }

    private static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();
    private static AuthUserDto ToDto(User user) => new(user.Id, user.Email);
}
