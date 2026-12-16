using System.Text.RegularExpressions;
using Kupido.Api.Options;

namespace Kupido.Api.Services;

/// <summary>
/// Legt Bilder im konfigurierten Volume ab. Dateinamen bestehen nur aus einer GUID und der
/// am Inhalt erkannten Endung; Pfade aus Benutzereingaben werden nie verwendet (REQ-INS-05).
/// </summary>
public sealed partial class LocalImageStorage(ImageStorageOptions options) : IImageStorage
{
    public async Task<string> SaveAsync(
        Guid imageId,
        ImageFileType type,
        byte[] content,
        CancellationToken cancellationToken = default)
    {
        var fileName = $"{imageId:N}.{ImageContentInspector.GetExtension(type)}";
        var path = Path.Combine(options.Path, fileName);
        await File.WriteAllBytesAsync(path, content, cancellationToken);
        return $"{ListingImageUrls.BasePath}/{fileName}";
    }

    public void DeleteByUrl(string imageUrl)
    {
        var fileName = GetManagedFileName(imageUrl);
        if (fileName is null)
        {
            return;
        }

        var path = Path.Combine(options.Path, fileName);
        try
        {
            File.Delete(path);
        }
        catch (DirectoryNotFoundException)
        {
            // Datei existiert bereits nicht mehr.
        }
    }

    private static string? GetManagedFileName(string imageUrl)
    {
        var prefix = $"{ListingImageUrls.BasePath}/";
        if (!imageUrl.StartsWith(prefix, StringComparison.Ordinal))
        {
            return null;
        }

        var fileName = imageUrl[prefix.Length..];
        return ManagedFileNamePattern().IsMatch(fileName) ? fileName : null;
    }

    [GeneratedRegex(@"^[0-9a-f]{32}\.(jpg|png|webp)$")]
    private static partial Regex ManagedFileNamePattern();
}
