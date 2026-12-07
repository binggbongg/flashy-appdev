using FlashyWorkbench.Core.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace FlashyWorkbench.IntegrationTests.Fixtures;

public sealed class PostgreSqlFixture
{
    public PostgreSqlContainer Container { get; } =
        new PostgreSqlBuilder("postgres:17-alpine")
            .WithDatabase("flashy_tests")
            .WithUsername("flashy_test")
            .WithPassword("local_test_only_password")
            .Build();

    public TestDbContextFactory Factory { get; private set; }
        = null!;

    public async Task StartAsync()
    {
        await Container.StartAsync();

        Factory = new TestDbContextFactory(
            Container.GetConnectionString());

        await using var db =
            Factory.CreateDbContext();

        await db.Database.MigrateAsync();
    }

    public async Task<Guid> CreateUserAsync()
    {
        var userId = Guid.NewGuid();

        var now = DateTime.UtcNow;

        await using var db =
            Factory.CreateDbContext();

        db.Users.Add(new User
        {
            Id = userId,

            DisplayName = $"Test User {userId:N}",

            CreatedAt = now,

            UpdatedAt = now
        });

        await db.SaveChangesAsync();

        return userId;
    }

    public async Task StopAsync()
    {
        await Container.DisposeAsync();
    }
}