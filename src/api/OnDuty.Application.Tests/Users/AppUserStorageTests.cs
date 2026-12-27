using Microsoft.EntityFrameworkCore;
using Npgsql;
using OnDuty.Application.Tests.Support;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Users;
using OnDuty.Persistence.Users;

namespace OnDuty.Application.Tests.Users;

[Collection(DatabaseCollection.Name)]
public class AppUserStorageTests(DatabaseFixture database)
{
    [Fact]
    public async Task Saved_user_loads_with_the_same_values()
    {
        var restaurant = await AddRestaurantAsync();
        var user = CreateStaff(restaurant, NewEmail());
        await SaveAsync(user);

        await using var context = database.CreateContext();
        var loaded = await context.Users.SingleAsync(saved => saved.Id == user.Id);

        Assert.Equal(user.Email, loaded.Email);
        Assert.Equal(user.DisplayName, loaded.DisplayName);
        Assert.Equal(restaurant.Id, loaded.RestaurantId);
        Assert.Equal(UserRole.Staff, loaded.Role);
        Assert.Equal(UserStatus.PendingApproval, loaded.Status);
    }

    [Fact]
    public async Task Database_refuses_a_second_account_with_the_same_email()
    {
        var restaurant = await AddRestaurantAsync();
        var email = NewEmail();
        await SaveAsync(CreateStaff(restaurant, email));

        var exception = await Assert.ThrowsAsync<DbUpdateException>(
            () => SaveAsync(CreateStaff(restaurant, email.ToUpperInvariant())));

        var databaseError = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, databaseError.SqlState);
        Assert.Equal("EmailIndex", databaseError.ConstraintName);
    }

    private static string NewEmail() => $"{Guid.NewGuid():N}@example.com";

    private static AppUser CreateStaff(Restaurant restaurant, string email) =>
        new(email, "Maya Chen", UserRole.Staff, restaurant.Id)
        {
            NormalizedEmail = email.ToUpperInvariant(),
        };

    private async Task<Restaurant> AddRestaurantAsync()
    {
        var restaurant = new Restaurant("Test Kitchen", $"test-{Guid.NewGuid():N}");

        await using var context = database.CreateContext();
        context.Add(restaurant);
        await context.SaveChangesAsync();

        return restaurant;
    }

    private async Task SaveAsync(AppUser user)
    {
        await using var context = database.CreateContext();
        context.Add(user);
        await context.SaveChangesAsync();
    }
}
