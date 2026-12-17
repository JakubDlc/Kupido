using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kupido.Api.Entities;
using Kupido.Api.Options;
using Kupido.Api.Repositories;
using Microsoft.Extensions.Options;

namespace Kupido.Api.Services;

/// <summary>Ergebnis eines Importversuchs der Demo-Vorlage.</summary>
public sealed record DemoSeedResult(bool Imported, int AccountsCreated, int ListingsCreated)
{
    public static DemoSeedResult Skipped { get; } = new(false, 0, 0);
}

/// <summary>
/// Spielt <c>demo/kupido-demo.json</c> beim Start ein (REQ-NF-04, Issue #90):
/// nur wenn aktiviert, nie in Production, idempotent über die stabilen <c>key</c>-Werte der Vorlage.
/// </summary>
public sealed class DemoDataSeeder(
    IUserRepository users,
    IListingRepository listings,
    IOptions<DemoDataOptions> options,
    IHostEnvironment environment,
    ILogger<DemoDataSeeder> logger,
    TimeProvider time,
    IImageStorage imageStorage)
{
    private const int MinimumPasswordLength = 8;

    /// <summary>Zustände der Vorlage → Texte, wie Formular und Filter sie verwenden.</summary>
    private static readonly IReadOnlyDictionary<string, string> Conditions = new Dictionary<string, string>
    {
        ["like-new"] = "Wie neu",
        ["very-good"] = "Sehr gut",
        ["good"] = "Gut",
        ["fair"] = "Gebraucht",
    };

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<DemoSeedResult> SeedIfEnabledAsync(CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        if (environment.IsProduction())
        {
            if (settings.Enabled)
            {
                logger.LogWarning("Demo-Daten: KUPIDO_SEED_DEMO ist gesetzt, in Production wird aber nie importiert.");
            }

            return DemoSeedResult.Skipped;
        }

        if (!settings.Enabled)
        {
            return DemoSeedResult.Skipped;
        }

        if (string.IsNullOrWhiteSpace(settings.Password) || settings.Password.Length < MinimumPasswordLength)
        {
            logger.LogWarning(
                "Demo-Daten werden nicht importiert: KUPIDO_DEMO_PASSWORD (DemoData__Password) fehlt oder ist kürzer als {MinimumLength} Zeichen.",
                MinimumPasswordLength);
            return DemoSeedResult.Skipped;
        }

        var path = System.IO.Path.IsPathRooted(settings.Path)
            ? settings.Path
            : System.IO.Path.Combine(environment.ContentRootPath, settings.Path);
        if (!File.Exists(path))
        {
            logger.LogWarning("Demo-Daten werden nicht importiert: Vorlage {Path} nicht gefunden (DemoData__Path).", path);
            return DemoSeedResult.Skipped;
        }

        DemoTemplate template;
        await using (var stream = File.OpenRead(path))
        {
            template = await JsonSerializer.DeserializeAsync<DemoTemplate>(stream, JsonOptions, cancellationToken)
                ?? throw new InvalidOperationException($"Demo-Vorlage {path} ist leer.");
        }

        var result = await ImportAsync(template, Path.GetDirectoryName(path)!, settings.Password, cancellationToken);
        logger.LogInformation(
            "Demo-Daten importiert: {Accounts} Konten und {Listings} Inserate neu angelegt.",
            result.AccountsCreated,
            result.ListingsCreated);
        return result;
    }

    private async Task<DemoSeedResult> ImportAsync(DemoTemplate template, string directory, string password, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow();
        var sellerIds = new Dictionary<string, Guid>();
        var accountsCreated = 0;
        foreach (var account in template.Accounts)
        {
            var id = IdFromKey(account.Key);
            var normalizedEmail = account.Email.Trim().ToUpperInvariant();
            if (await users.FindByIdAsync(id, cancellationToken) is not null)
            {
                sellerIds[account.Key] = id;
                continue;
            }

            // Adresse schon anderweitig registriert: vorhandenes Konto verwenden, nichts überschreiben.
            var existing = await users.FindByNormalizedEmailAsync(normalizedEmail, cancellationToken);
            if (existing is not null)
            {
                sellerIds[account.Key] = existing.Id;
                continue;
            }

            await users.AddAsync(new User
            {
                Id = id,
                Email = account.Email.Trim(),
                NormalizedEmail = normalizedEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                CreatedAtUtc = now.UtcDateTime,
                Name = account.DisplayName,
            }, cancellationToken);
            sellerIds[account.Key] = id;
            accountsCreated++;
        }

        var categories = template.Categories.ToDictionary(category => category.Key, category => category.Name);
        var listingsCreated = 0;
        for (var index = 0; index < template.Listings.Count; index++)
        {
            var item = template.Listings[index];
            var id = IdFromKey(item.Key);
            var existing = await listings.GetByIdAsync(id, cancellationToken);
            if (existing is not null)
            {
                // Nur unveränderte, bildlose Demo-Produkte aus der alten Vorlage nachrüsten.
                if (existing.SellerId == IdFromKey(item.SellerKey) && existing.ImageUrls.Count == 0
                    && existing.Title == item.Title && existing.Description == item.Description)
                {
                    existing.ImageUrls = await ImportImagesAsync(item, directory, cancellationToken);
                }

                continue;
            }

            await listings.AddAsync(new Listing
            {
                Id = id,
                Title = item.Title,
                Description = item.Description,
                Price = item.PriceCents / 100m,
                Category = categories[item.CategoryKey],
                Location = item.Location,
                Condition = Conditions.TryGetValue(item.Condition, out var label) ? label : item.Condition,
                ImageUrls = await ImportImagesAsync(item, directory, cancellationToken),
                // Neueste zuerst entspricht der Reihenfolge der Vorlage.
                CreatedAt = now.AddHours(-index),
                SellerId = sellerIds[item.SellerKey],
            }, cancellationToken);
            listingsCreated++;
        }

        // Beide Repositories teilen sich den DbContext des Scopes: ein SaveChanges speichert Konten und Inserate gemeinsam.
        await users.SaveChangesAsync(cancellationToken);
        return new DemoSeedResult(true, accountsCreated, listingsCreated);
    }

    private async Task<List<string>> ImportImagesAsync(
        DemoListing item, string directory, CancellationToken cancellationToken)
    {
        var urls = new List<string>();
        foreach (var file in (item.Images ?? []).Distinct().Take(ListingService.MaxImages))
        {
            if (Path.GetFileName(file) != file || !file.EndsWith(".webp", StringComparison.Ordinal))
            {
                throw new InvalidDataException($"Ungültiger Demo-Bildname für {item.Key}.");
            }

            var path = Path.Combine(directory, "images", file);
            if (!File.Exists(path) || new FileInfo(path).Length > ListingService.MaxImageBytes)
            {
                logger.LogWarning("Demo-Bild {File} fehlt oder ist zu groß.", file);
                continue;
            }

            var bytes = await File.ReadAllBytesAsync(path, cancellationToken);
            if (ImageContentInspector.Detect(bytes) != ImageFileType.WebP)
            {
                throw new InvalidDataException($"Kein WebP-Bild: {file}");
            }

            var imageId = IdFromKey($"{item.Key}/{file}");
            urls.Add(await imageStorage.SaveAsync(imageId, ImageFileType.WebP, bytes, cancellationToken));
        }

        return urls;
    }

    /// <summary>Stabile Id aus dem Vorlagen-Key: gleicher Key → gleiche Id auf jedem Rechner.</summary>
    public static Guid IdFromKey(string key)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes("kupido-demo:" + key));
        var bytes = hash[..16];
        bytes[7] = (byte)((bytes[7] & 0x0F) | 0x50); // Version 5 (namensbasiert)
        bytes[8] = (byte)((bytes[8] & 0x3F) | 0x80); // RFC-4122-Variante
        return new Guid(bytes);
    }

    private sealed record DemoTemplate(
        IReadOnlyList<DemoAccount> Accounts,
        IReadOnlyList<DemoCategory> Categories,
        IReadOnlyList<DemoListing> Listings);

    private sealed record DemoAccount(string Key, string DisplayName, string Email);

    private sealed record DemoCategory(string Key, string Name);

    private sealed record DemoListing(
        string Key,
        string SellerKey,
        string CategoryKey,
        string Title,
        string Description,
        long PriceCents,
        string Location,
        string Condition,
        string[]? Images);
}
