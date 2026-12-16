using Kupido.Tests.Infrastructure.Probe;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Respawn;
using Respawn.Graph;
using Testcontainers.PostgreSql;

namespace Kupido.Tests.Infrastructure;

/// <summary>
/// Gemeinsame Factory für alle Integrationstests (REQ-NF-03).
/// Startet einmal pro Testlauf ein wegwerfbares PostgreSQL (Testcontainers),
/// richtet die App darauf aus, wendet die Migrations aller registrierten DbContexts an
/// und ersetzt die Authentifizierung durch das Test-Schema (<see cref="TestAuthHandler"/>).
/// Nutzung: Testklasse von <see cref="IntegrationTest"/> ableiten.
/// </summary>
public sealed class KupidoApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    /// <summary>Gleiches Major-Image wie in docker-compose.yml.</summary>
    public const string PostgresImage = "postgres:17.12-bookworm";

    /// <summary>Name des Connection-Strings, den auch docker-compose.yml setzt.</summary>
    public const string ConnectionStringName = "DefaultConnection";

    /// <summary>Nur für Tests; kein echtes Secret.</summary>
    public const string JwtTestKey = "kupido-integration-tests-signing-key-0123456789";

    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder(PostgresImage).Build();
    private readonly string _imageStoragePath = Path.Combine(
        Path.GetTempPath(), "kupido-tests-images-" + Guid.NewGuid().ToString("N"));
    private readonly List<Type> _dbContextTypes = [];
    private Respawner? _respawner;

    public string ConnectionString => _database.GetConnectionString();

    /// <summary>Eigener temporärer Bildspeicher je Testlauf (REQ-INS-05).</summary>
    public string ImageStoragePath => _imageStoragePath;

    /// <summary>Alle DbContexts, die die App (inkl. Test-Registrierungen) kennt und migriert werden.</summary>
    public IReadOnlyList<Type> DbContextTypes => _dbContextTypes;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        // UseSetting wirkt schon auf builder.Configuration in Program.cs,
        // also auch auf AddDbContext(... GetConnectionString("DefaultConnection")).
        builder.UseSetting($"ConnectionStrings:{ConnectionStringName}", ConnectionString);
        // Fester Schlüssel, damit echte Logins (POST /api/auth/login) im Test Tokens ausstellen können.
        builder.UseSetting("Jwt:Key", JwtTestKey);
        builder.UseSetting("ImageStorage:Path", _imageStoragePath);

        builder.ConfigureTestServices(services =>
        {
            services.AddDbContext<TestProbeDbContext>(options => TestProbeDbContext.Configure(options, ConnectionString));
            services.AddTestAuthentication();
            services.AddScoped<ITestUserSeeder, UserTableTestUserSeeder>();
            services.AddControllers().AddApplicationPart(typeof(KupidoApiFactory).Assembly);

            var contextTypes = services
                .Select(descriptor => descriptor.ServiceType)
                .Where(type => type.IsClass && typeof(DbContext).IsAssignableFrom(type))
                .Distinct()
                .ToList();
            lock (_dbContextTypes)
            {
                _dbContextTypes.Clear();
                _dbContextTypes.AddRange(contextTypes);
            }
        });
    }

    public async Task InitializeAsync()
    {
        await _database.StartAsync();
        _ = Server; // Host bauen, damit ConfigureWebHost gelaufen ist

        using var scope = Services.CreateScope();
        foreach (var type in DbContextTypes)
        {
            var context = (DbContext)scope.ServiceProvider.GetRequiredService(type);
            await context.Database.MigrateAsync();
        }
    }

    /// <summary>Leert alle Tabellen außer den Migrations-Historien. Läuft vor jedem <see cref="IntegrationTest"/>.</summary>
    public async Task ResetDatabaseAsync()
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        _respawner ??= await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public"],
            TablesToIgnore = [new Table("__EFMigrationsHistory"), new Table(TestProbeDbContext.MigrationsHistoryTable)],
        });
        await _respawner.ResetAsync(connection);
        if (Directory.Exists(_imageStoragePath))
        {
            foreach (var file in Directory.EnumerateFiles(_imageStoragePath))
            {
                File.Delete(file);
            }
        }
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _database.DisposeAsync();
        if (Directory.Exists(_imageStoragePath))
        {
            Directory.Delete(_imageStoragePath, recursive: true);
        }
    }
}
