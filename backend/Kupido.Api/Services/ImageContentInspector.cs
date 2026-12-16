namespace Kupido.Api.Services;

/// <summary>
/// Erkennt das Bildformat am tatsächlichen Dateiinhalt (Magic Bytes), nicht an Endung
/// oder Content-Type. Nicht erkannte Inhalte (auch SVG) werden abgelehnt (REQ-INS-05).
/// </summary>
public static class ImageContentInspector
{
    private static ReadOnlySpan<byte> PngSignature => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    public static ImageFileType? Detect(ReadOnlySpan<byte> content)
    {
        if (content.Length >= 3 && content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF)
        {
            return ImageFileType.Jpeg;
        }

        if (content.Length >= PngSignature.Length && content[..PngSignature.Length].SequenceEqual(PngSignature))
        {
            return ImageFileType.Png;
        }

        if (content.Length >= 12
            && content[..4].SequenceEqual("RIFF"u8)
            && content[8..12].SequenceEqual("WEBP"u8))
        {
            return ImageFileType.WebP;
        }

        return null;
    }

    public static string GetExtension(ImageFileType type) => type switch
    {
        ImageFileType.Jpeg => "jpg",
        ImageFileType.Png => "png",
        ImageFileType.WebP => "webp",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported image type.")
    };
}
