using Microsoft.EntityFrameworkCore;
using OnDuty.Persistence;
using Testcontainers.PostgreSql;

namespace OnDuty.Application.Tests.Support;

/// <summary>Starts a throwaway PostgreSQL in Docker and creates the tables with the real migrations.</summary>
public class DatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17").Build();

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync() => await _container.DisposeAsync();

    public AppDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(ConnectionString).Options);
}
