using FlashyWorkbench.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlashyWorkbench.IntegrationTests.Fixtures;

public sealed class TestDbContextFactory
    : IDbContextFactory<AppDbContext>
{
    private readonly DbContextOptions<AppDbContext>
        _options;

    public TestDbContextFactory(
        string connectionString)
    {
        _options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(
                    connectionString,
                    npgsql =>
                        npgsql.MigrationsHistoryTable(
                            "__EFMigrationsHistory",
                            "flashy"))
                .Options;
    }

    public AppDbContext CreateDbContext()
    {
        return new AppDbContext(_options);
    }

    public Task<AppDbContext> CreateDbContextAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(
            CreateDbContext());
    }
}