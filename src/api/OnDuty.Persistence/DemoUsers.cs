using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnDuty.Domain.Users;
using OnDuty.Persistence.Users;

namespace OnDuty.Persistence;

/// <summary>Adds one invented account for every sign-in case to a development database without users.</summary>
public static class DemoUsers
{
    private const string _password = "demo-password";

    public static async Task SeedAsync(AppDbContext context, UserManager<AppUser> userManager)
    {
        if (await context.Users.AnyAsync())
        {
            return;
        }

        var restaurant = await context.Restaurants.SingleAsync(restaurant => restaurant.Slug == "demo-kitchen");

        var staff = new AppUser("staff@example.com", "Alex Rivera", UserRole.Staff, restaurant.Id) { EmailConfirmed = true };
        var admin = new AppUser("admin@example.com", "Sofia Kim", UserRole.Admin, restaurant.Id) { EmailConfirmed = true };
        var superAdmin = new AppUser("superadmin@example.com", "Robin Blake", UserRole.SuperAdmin, restaurantId: null) { EmailConfirmed = true };
        var waiting = new AppUser("waiting@example.com", "Sam Patel", UserRole.Staff, restaurant.Id) { EmailConfirmed = true };
        var unverified = new AppUser("unverified@example.com", "Lena Novak", UserRole.Staff, restaurant.Id);

        staff.Approve();

        foreach (var user in new[] { staff, admin, superAdmin, waiting, unverified })
        {
            await CreateAsync(userManager, user);
        }
    }

    private static async Task CreateAsync(UserManager<AppUser> userManager, AppUser user)
    {
        var result = await userManager.CreateAsync(user, _password);

        if (!result.Succeeded)
        {
            var errors = string.Join(" ", result.Errors.Select(error => error.Description));

            throw new InvalidOperationException($"The demo user {user.Email} could not be created. {errors}");
        }
    }
}
