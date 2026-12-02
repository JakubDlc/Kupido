namespace Kupido.Api.Options;

public sealed class JwtOptions
{
    public string Key { get; init; } = string.Empty;
    public string Issuer { get; init; } = "Kupido.Api";
    public string Audience { get; init; } = "Kupido.Frontend";
    public int ExpiryMinutes { get; init; } = 60;
}
