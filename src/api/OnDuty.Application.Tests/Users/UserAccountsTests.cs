using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OnDuty.Application.Interfaces;
using OnDuty.Application.Tests.Support;
using OnDuty.Application.Users;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Users;
using OnDuty.Persistence;
using OnDuty.Persistence.Users;

namespace OnDuty.Application.Tests.Users;

[Collection(DatabaseCollection.Name)]
public class UserAccountsTests(DatabaseFixture database) : IDisposable
{
    private const string Password = "correct-password";
    private const string WrongPassword = "wrong-password";
    private const int TriesBeforeLockout = 5;

    private readonly ServiceProvider _services = new ServiceCollection()
        .AddLogging()
        .AddPersistence(database.ConnectionString)
        .BuildServiceProvider();

    private readonly string _email = $"{Guid.NewGuid():N}@example.com";

    public void Dispose() => _services.Dispose();

    [Fact]
    public async Task Right_email_and_password_give_the_account()
    {
        var restaurant = await AddRestaurantAsync();
        var user = await AddUserAsync(UserRole.Staff, restaurant);

        var account = await FindAsync(_email, Password);

        var expected = new UserAccount(
            user.Id,
            "Maya Chen",
            UserRole.Staff,
            UserStatus.PendingApproval,
            EmailConfirmed: false,
            restaurant.Slug);
        Assert.Equal(expected, account);
    }

    [Fact]
    public async Task Capital_letters_in_the_email_do_not_matter()
    {
        await AddUserAsync(UserRole.Staff, await AddRestaurantAsync());

        Assert.NotNull(await FindAsync(_email.ToUpperInvariant(), Password));
    }

    [Fact]
    public async Task Wrong_password_gives_nothing()
    {
        await AddUserAsync(UserRole.Staff, await AddRestaurantAsync());

        Assert.Null(await FindAsync(_email, WrongPassword));
    }

    [Fact]
    public async Task Unknown_email_gives_nothing()
    {
        Assert.Null(await FindAsync(_email, Password));
    }

    [Fact]
    public async Task SuperAdmin_has_no_restaurant()
    {
        await AddUserAsync(UserRole.SuperAdmin, restaurant: null);

        var account = await FindAsync(_email, Password);

        Assert.NotNull(account);
        Assert.Equal(UserRole.SuperAdmin, account.Role);
        Assert.Null(account.RestaurantSlug);
    }

    [Fact]
    public async Task Too_many_wrong_passwords_lock_the_account_even_for_the_right_password()
    {
        await AddUserAsync(UserRole.Staff, await AddRestaurantAsync());

        await TryWrongPasswordAsync(TriesBeforeLockout);

        Assert.Null(await FindAsync(_email, Password));
    }

    [Fact]
    public async Task Right_password_starts_the_count_of_wrong_ones_again()
    {
        await AddUserAsync(UserRole.Staff, await AddRestaurantAsync());

        await TryWrongPasswordAsync(TriesBeforeLockout - 1);
        await FindAsync(_email, Password);
        await TryWrongPasswordAsync(TriesBeforeLockout - 1);

        Assert.NotNull(await FindAsync(_email, Password));
    }

    [Fact]
    public async Task Id_of_a_user_gives_the_account()
    {
        var restaurant = await AddRestaurantAsync();
        var user = await AddUserAsync(UserRole.Admin, restaurant);

        var account = await FindByIdAsync(user.Id);

        Assert.NotNull(account);
        Assert.Equal(user.Id, account.Id);
        Assert.Equal(UserRole.Admin, account.Role);
        Assert.Equal(restaurant.Slug, account.RestaurantSlug);
    }

    [Fact]
    public async Task Unknown_id_gives_nothing()
    {
        Assert.Null(await FindByIdAsync(Guid.NewGuid()));
    }

    private async Task<UserAccount?> FindAsync(string email, string password)
    {
        await using var scope = _services.CreateAsyncScope();
        var userAccounts = scope.ServiceProvider.GetRequiredService<IUserAccounts>();

        return await userAccounts.FindByCredentialsAsync(email, password, CancellationToken.None);
    }

    private async Task<UserAccount?> FindByIdAsync(Guid id)
    {
        await using var scope = _services.CreateAsyncScope();
        var userAccounts = scope.ServiceProvider.GetRequiredService<IUserAccounts>();

        return await userAccounts.FindByIdAsync(id, CancellationToken.None);
    }

    private async Task TryWrongPasswordAsync(int times)
    {
        for (var i = 0; i < times; i++)
        {
            await FindAsync(_email, WrongPassword);
        }
    }

    private async Task<Restaurant> AddRestaurantAsync()
    {
        var restaurant = new Restaurant("Test Kitchen", $"test-{Guid.NewGuid():N}");

        await using var context = database.CreateContext();
        context.Add(restaurant);
        await context.SaveChangesAsync();

        return restaurant;
    }

    private async Task<AppUser> AddUserAsync(UserRole role, Restaurant? restaurant)
    {
        await using var scope = _services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = new AppUser(_email, "Maya Chen", role, restaurant?.Id);

        var created = await userManager.CreateAsync(user, Password);
        Assert.True(created.Succeeded, string.Join(" ", created.Errors.Select(error => error.Description)));

        return user;
    }
}
