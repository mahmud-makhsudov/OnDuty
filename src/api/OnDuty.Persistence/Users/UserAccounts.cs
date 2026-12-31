using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnDuty.Application.Interfaces;
using OnDuty.Application.Users;

namespace OnDuty.Persistence.Users;

internal class UserAccounts(UserManager<AppUser> userManager, AppDbContext context) : IUserAccounts
{
    public async Task<UserAccount?> FindByCredentialsAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null || await userManager.IsLockedOutAsync(user))
        {
            return null;
        }

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            await userManager.AccessFailedAsync(user);
            return null;
        }

        await userManager.ResetAccessFailedCountAsync(user);

        return await ToAccountAsync(user, cancellationToken);
    }

    public async Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(id.ToString());

        if (user is null)
        {
            return null;
        }

        return await ToAccountAsync(user, cancellationToken);
    }

    private async Task<UserAccount> ToAccountAsync(AppUser user, CancellationToken cancellationToken)
    {
        var restaurantSlug = await context.Restaurants
            .Where(restaurant => restaurant.Id == user.RestaurantId)
            .Select(restaurant => restaurant.Slug)
            .SingleOrDefaultAsync(cancellationToken);

        return new UserAccount(user.Id, user.DisplayName, user.Role, user.Status, user.EmailConfirmed, restaurantSlug);
    }
}
