using Kupido.Tests.Infrastructure.Probe;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Kupido.Tests.Infrastructure;

/// <summary>
/// REQ-NF-03: Integrationstests laufen gegen eine isolierte Testdatenbank.
/// </summary>
public sealed class TestDatabaseTests(KupidoApiFactory factory) : IntegrationTest(factory)
{
    [Fact, Trait("Req", "REQ-NF-03")]
    public void App_UsesContainerDatabase_NotComposeDatabase()
    {
        var configured = Factory.Services.GetRequiredService<IConfiguration>()
            .GetConnectionString(KupidoApiFactory.ConnectionStringName);

        Assert.Equal(Factory.ConnectionString, configured);

        var builder = new NpgsqlConnectionStringBuilder(configured);
        Assert.NotEqual("db", builder.Host);
        Assert.NotEqual(5432, builder.Port);
    }

    [Fact, Trait("Req", "REQ-NF-03")]
    public async Task AllRegisteredDbContexts_HaveAllMigrationsApplied()
    {
        Assert.Contains(typeof(TestProbeDbContext), Factory.DbContextTypes);

        using var scope = Factory.Services.CreateScope();
        foreach (var type in Factory.DbContextTypes)
        {
            var context = (DbContext)scope.ServiceProvider.GetRequiredService(type);
            Assert.Empty(await context.Database.GetPendingMigrationsAsync());
            Assert.NotEmpty(await context.Database.GetAppliedMigrationsAsync());
        }
    }

    // Die beiden Isolation-Tests legen dieselbe Zeile an. Läuft der zweite Test,
    // ohne dass vorher zurückgesetzt wurde, schlägt er fehl – egal in welcher Reihenfolge.
    [Fact, Trait("Req", "REQ-NF-03")]
    public Task Isolation_FirstTest_StartsWithEmptyDatabase() => AssertEmptyThenInsertAsync();

    [Fact, Trait("Req", "REQ-NF-03")]
    public Task Isolation_SecondTest_StartsWithEmptyDatabase() => AssertEmptyThenInsertAsync();

    [Fact, Trait("Req", "REQ-NF-03")]
    public async Task ResetDatabase_RemovesData_KeepsMigrationHistory()
    {
        await InsertProbeAsync("before-reset");

        await Factory.ResetDatabaseAsync();

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TestProbeDbContext>();
        Assert.Equal(0, await context.Entries.CountAsync());
        Assert.Empty(await context.Database.GetPendingMigrationsAsync());
    }

    private async Task AssertEmptyThenInsertAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TestProbeDbContext>();

        Assert.Equal(0, await context.Entries.CountAsync());
        await InsertProbeAsync("isolation");
        Assert.Equal(1, await context.Entries.CountAsync());
    }

    private async Task InsertProbeAsync(string value)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TestProbeDbContext>();
        context.Entries.Add(new ProbeEntry { Value = value });
        await context.SaveChangesAsync();
    }
}
