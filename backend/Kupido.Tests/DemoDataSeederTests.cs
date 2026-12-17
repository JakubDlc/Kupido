using System.Net;
using System.Net.Http.Json;
using Kupido.Api.Data;
using Kupido.Api.DTOs;
using Kupido.Api.Options;
using Kupido.Api.Repositories;
using Kupido.Api.Services;
using Kupido.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Kupido.Tests;

/// <summary>REQ-NF-04: Demo-Vorlage beim Start einspielen (Issue #90).</summary>
public sealed class DemoDataSeederTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    /// <summary>Nur für Tests; kein echtes Passwort.</summary>
    private const string DemoPassword = "demo-password-for-tests";

    [Fact, Trait("Req", "REQ-NF-04")]
    public async Task Seed_EmptyDatabase_CreatesAccountsAndListingsFromTemplate()
    {
        var result = await SeedAsync();

        Assert.Equal(10, result.AccountsCreated);
        Assert.Equal(42, result.ListingsCreated);
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        Assert.Equal(10, await db.Users.CountAsync());
        Assert.Equal(42, await db.Listings.CountAsync());

        var speaker = await db.Listings.Include(l => l.Seller)
            .SingleAsync(l => l.Title == "Bluetooth-Lautsprecher in Blau");
        Assert.Equal("kupido-demo-01@example.invalid", speaker.Seller!.Email);
        Assert.Equal("Demo Konto 01", speaker.Seller.Name);
        Assert.Equal(32.00m, speaker.Price);
        Assert.Equal("Elektronik", speaker.Category);
        Assert.Equal("Salzburg", speaker.Location);
        using var client = Factory.CreateAnonymousClient();
        using var template = System.Text.Json.JsonDocument.Parse(await File.ReadAllTextAsync(TemplatePath()));
        foreach (var item in template.RootElement.GetProperty("listings").EnumerateArray())
        {
            var id = DemoDataSeeder.IdFromKey(item.GetProperty("key").GetString()!);
            var listing = await db.Listings.SingleAsync(l => l.Id == id);
            var files = item.GetProperty("images");
            Assert.Equal(files.GetArrayLength(), listing.ImageUrls.Count);
            for (var index = 0; index < listing.ImageUrls.Count; index++)
            {
                var response = await client.GetAsync(listing.ImageUrls[index]);
                Assert.Equal("image/webp", response.Content.Headers.ContentType?.MediaType);
                var path = Path.Combine(Path.GetDirectoryName(TemplatePath())!, "images", files[index].GetString()!);
                Assert.Equal(await File.ReadAllBytesAsync(path), await response.Content.ReadAsByteArrayAsync());
            }
        }
    }

    [Fact, Trait("Req", "REQ-NF-04")]
    public async Task Seed_MapsTemplateConditionsToGermanLabels()
    {
        await SeedAsync();

        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        var conditions = await db.Listings.Select(l => l.Condition).Distinct().ToListAsync();
        Assert.Equal(["Gebraucht", "Gut", "Sehr gut", "Wie neu"], conditions.Order().ToArray());
        var speaker = await db.Listings.SingleAsync(l => l.Title == "Bluetooth-Lautsprecher in Blau");
        Assert.Equal("Gut", speaker.Condition); // Vorlage: "good"
    }

    [Fact, Trait("Req", "REQ-NF-04")]
    public async Task Seed_Twice_KeepsRowCounts()
    {
        await SeedAsync();

        var second = await SeedAsync();

        Assert.Equal(0, second.AccountsCreated);
        Assert.Equal(0, second.ListingsCreated);
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        Assert.Equal(10, await db.Users.CountAsync());
        Assert.Equal(42, await db.Listings.CountAsync());
    }

    [Fact, Trait("Req", "REQ-NF-04")]
    public async Task Seed_InProduction_ImportsNothing()
    {
        var result = await SeedAsync(environment: Environments.Production);

        Assert.False(result.Imported);
        await AssertDatabaseEmptyAsync();
    }

    [Fact, Trait("Req", "REQ-NF-04")]
    public async Task Seed_NotEnabled_ImportsNothing()
    {
        var result = await SeedAsync(enabled: false);

        Assert.False(result.Imported);
        await AssertDatabaseEmptyAsync();
    }

    [Theory, Trait("Req", "REQ-NF-04")]
    [InlineData("")]
    [InlineData("short")]
    public async Task Seed_WithoutUsableDemoPassword_ImportsNothingAndWarns(string password)
    {
        var logger = new ListLogger<DemoDataSeeder>();

        var result = await SeedAsync(password: password, logger: logger);

        Assert.False(result.Imported);
        await AssertDatabaseEmptyAsync();
        Assert.Contains(logger.Entries, entry => entry.Level == LogLevel.Warning && entry.Message.Contains("KUPIDO_DEMO_PASSWORD"));
    }

    [Fact, Trait("Req", "REQ-NF-04")]
    public async Task Login_AsDemoUserWithDemoPassword_ReturnsOk()
    {
        await SeedAsync();
        using var client = Factory.CreateAnonymousClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new AuthCredentialsDto
        {
            Email = "kupido-demo-01@example.invalid",
            Password = DemoPassword,
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.False(string.IsNullOrWhiteSpace(body?.Token));
    }

    private async Task<DemoSeedResult> SeedAsync(
        bool enabled = true,
        string password = DemoPassword,
        string environment = "Development",
        ILogger<DemoDataSeeder>? logger = null)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var seeder = new DemoDataSeeder(
            scope.ServiceProvider.GetRequiredService<IUserRepository>(),
            scope.ServiceProvider.GetRequiredService<IListingRepository>(),
            Microsoft.Extensions.Options.Options.Create(new DemoDataOptions
            {
                Enabled = enabled,
                Password = password,
                Path = TemplatePath(),
            }),
            new FakeHostEnvironment(environment),
            logger ?? new ListLogger<DemoDataSeeder>(),
            TimeProvider.System,
            scope.ServiceProvider.GetRequiredService<IImageStorage>());
        return await seeder.SeedIfEnabledAsync();
    }

    private async Task AssertDatabaseEmptyAsync()
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
        Assert.Equal(0, await db.Users.CountAsync());
        Assert.Equal(0, await db.Listings.CountAsync());
    }

    /// <summary>Sucht vom Testausgabeordner aufwärts nach demo/kupido-demo.json im Repository.</summary>
    private static string TemplatePath()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "demo", "kupido-demo.json");
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new FileNotFoundException("demo/kupido-demo.json nicht gefunden.");
    }

    private sealed class FakeHostEnvironment(string environmentName) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = environmentName;
        public string ApplicationName { get; set; } = "Kupido.Api";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}

/// <summary>Logger, der Einträge für Assertions sammelt.</summary>
public sealed class ListLogger<T> : ILogger<T>
{
    public List<(LogLevel Level, string Message)> Entries { get; } = [];

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        => Entries.Add((logLevel, formatter(state, exception)));
}
