using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

namespace Kupido.Tests.Infrastructure.Probe;

/// <summary>
/// Kleiner DbContext nur im Testprojekt. Weist nach, dass die Factory Migrations anwendet
/// und die Datenbank zwischen Tests zurücksetzt, solange die API selbst noch keinen DbContext hat.
/// Eigene Migrations-Historie, damit er die Migrations der App nicht berührt.
/// </summary>
public sealed class TestProbeDbContext(DbContextOptions<TestProbeDbContext> options) : DbContext(options)
{
    public const string MigrationsHistoryTable = "__TestProbeMigrationsHistory";

    public DbSet<ProbeEntry> Entries => Set<ProbeEntry>();

    public static void Configure(DbContextOptionsBuilder options, string connectionString) =>
        options
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable(MigrationsHistoryTable))
            // Migration ist handgeschrieben (ohne Model-Snapshot).
            .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<ProbeEntry>().ToTable("test_probe_entries");
}

public sealed class ProbeEntry
{
    public int Id { get; set; }
    public required string Value { get; set; }
}

[DbContext(typeof(TestProbeDbContext))]
[Migration("20261202000000_CreateProbeEntries")]
public sealed class CreateProbeEntries : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.CreateTable(
            name: "test_probe_entries",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Value = table.Column<string>(type: "text", nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_test_probe_entries", x => x.Id));

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "test_probe_entries");
}
