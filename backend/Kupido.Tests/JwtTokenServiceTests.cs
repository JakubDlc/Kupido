using Kupido.Api.Entities;
using Kupido.Api.Options;
using Kupido.Api.Services;
using Microsoft.Extensions.Options;

namespace Kupido.Tests;

public sealed class JwtTokenServiceTests
{
    [Fact, Trait("Req", "REQ-NF-002")]
    public void CreateToken_WithoutSigningKey_ThrowsConfigurationError()
    {
        var service = new JwtTokenService(Options.Create(new JwtOptions()));
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "person@example.com",
            NormalizedEmail = "PERSON@EXAMPLE.COM",
            PasswordHash = "not-used",
        };

        Assert.Throws<MissingJwtKeyException>(() => service.CreateToken(user));
    }
}
