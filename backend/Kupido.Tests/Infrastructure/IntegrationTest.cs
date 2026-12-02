namespace Kupido.Tests.Infrastructure;

/// <summary>
/// Alle Integrationstests teilen sich über diese Collection eine <see cref="KupidoApiFactory"/>
/// (ein Container pro Testlauf). Tests innerhalb der Collection laufen nacheinander.
/// </summary>
[CollectionDefinition(Name)]
public sealed class IntegrationCollection : ICollectionFixture<KupidoApiFactory>
{
    public const string Name = "Integration";
}

/// <summary>
/// Basisklasse für Integrationstests: setzt vor jedem Test die Datenbank zurück,
/// damit kein Test die Daten eines anderen sieht (REQ-NF-03).
/// </summary>
[Collection(IntegrationCollection.Name)]
public abstract class IntegrationTest(KupidoApiFactory factory) : IAsyncLifetime
{
    protected KupidoApiFactory Factory { get; } = factory;

    public virtual Task InitializeAsync() => Factory.ResetDatabaseAsync();

    public virtual Task DisposeAsync() => Task.CompletedTask;
}
