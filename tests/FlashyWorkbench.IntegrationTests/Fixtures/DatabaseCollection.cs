using Xunit;

namespace FlashyWorkbench.IntegrationTests.Fixtures;

public sealed class DatabaseFixture : IAsyncLifetime
{
    public PostgreSqlFixture Database { get; }
        = new();

    public async Task InitializeAsync()
    {
        try
        {
            await Database.StartAsync();
        }
        catch
        {
            await Database.StopAsync();
            throw;
        }
    }

    public async Task DisposeAsync()
    {
        await Database.StopAsync();
    }
}

[CollectionDefinition("PostgreSQL Integration")]
public sealed class DatabaseCollection
    : ICollectionFixture<DatabaseFixture>
{
}