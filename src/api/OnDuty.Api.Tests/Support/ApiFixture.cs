using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnDuty.Domain.Restaurants;
using OnDuty.Persistence;
using Testcontainers.PostgreSql;

namespace OnDuty.Api.Tests.Support;

/// <summary>Runs the real API with its demo data on a throwaway PostgreSQL in Docker.</summary>
public class ApiFixture : IAsyncLifetime
{
    public const string OwnRestaurant = "demo-kitchen";
    public const string OtherRestaurant = "other-kitchen";
    public const string Password = "demo-password";

    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:17").Build();

    private WebApplicationFactory<Program>? _api;

    public IServiceProvider Services => Api.Services;

    private WebApplicationFactory<Program> Api =>
        _api ?? throw new InvalidOperationException("The API has not started yet.");

    public async Task InitializeAsync()
    {
        await _database.StartAsync();

        var connectionString = _database.GetConnectionString();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connectionString).Options;

        await using (var context = new AppDbContext(options))
        {
            await context.Database.MigrateAsync();
        }

        _api = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("ConnectionStrings:OnDuty", connectionString);
        });

        await using var scope = Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        database.Restaurants.Add(new Restaurant("Other Kitchen", OtherRestaurant));
        await database.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        if (_api is not null)
        {
            await _api.DisposeAsync();
        }

        await _database.DisposeAsync();
    }

    public HttpClient CreateClient() => Api.CreateClient();

    public async Task<HttpClient> SignInAsync(string email)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/sign-in", new { email, password = Password });
        response.EnsureSuccessStatusCode();

        return client;
    }
}
