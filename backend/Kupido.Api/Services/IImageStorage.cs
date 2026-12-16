namespace Kupido.Api.Services;

public enum ImageFileType
{
    Jpeg,
    Png,
    WebP
}

/// <summary>Öffentlicher Pfad, unter dem hochgeladene Bilder ausgeliefert werden (REQ-INS-05).</summary>
public static class ListingImageUrls
{
    public const string BasePath = "/api/images";
}

/// <summary>Speichert hochgeladene Inseratsbilder unter zufälligen Dateinamen (REQ-INS-05).</summary>
public interface IImageStorage
{
    /// <summary>Speichert den Inhalt und liefert die feste öffentliche URL für <c>ImageUrls</c>.</summary>
    Task<string> SaveAsync(Guid imageId, ImageFileType type, byte[] content, CancellationToken cancellationToken = default);

    /// <summary>Löscht eine verwaltete Bilddatei; fremde URLs werden ignoriert.</summary>
    void DeleteByUrl(string imageUrl);
}
