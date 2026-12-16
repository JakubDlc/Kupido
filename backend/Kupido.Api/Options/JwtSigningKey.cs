using System.Security.Cryptography;

namespace Kupido.Api.Options;

/// <summary>
/// Bestimmt beim Start einmal den JWT-Signaturschlüssel, den Ausstellen und Prüfen gemeinsam nutzen (REQ-NF-02).
/// Ohne konfigurierten Schlüssel: außerhalb von Production ein zufälliger Ersatzschlüssel, in Production ein Startfehler.
/// </summary>
public static class JwtSigningKey
{
    public const string MissingInProductionMessage =
        "Jwt:Key ist nicht gesetzt. In Production startet Kupido nur mit einem JWT-Schlüssel: " +
        "Umgebungsvariable Jwt__Key setzen (docker compose: JWT_KEY in .env).";

    public static string Resolve(string? configuredKey, IHostEnvironment environment, out bool usedFallback)
    {
        if (!string.IsNullOrWhiteSpace(configuredKey))
        {
            usedFallback = false;
            return configuredKey;
        }

        if (environment.IsProduction())
        {
            throw new InvalidOperationException(MissingInProductionMessage);
        }

        usedFallback = true;
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }
}
