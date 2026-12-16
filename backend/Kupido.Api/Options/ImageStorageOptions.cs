namespace Kupido.Api.Options;

/// <summary>Dateispeicher für hochgeladene Inseratsbilder (REQ-INS-05).</summary>
public sealed class ImageStorageOptions
{
    public string Path { get; init; } = string.Empty;
}
