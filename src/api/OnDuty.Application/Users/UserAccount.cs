using OnDuty.Domain.Users;

namespace OnDuty.Application.Users;

public record UserAccount(Guid Id, string DisplayName, UserRole Role, UserStatus Status, bool EmailConfirmed, string? RestaurantSlug)
{
    public bool CanSee(string restaurantSlug)
    {
        if (Status != UserStatus.Approved)
        {
            return false;
        }

        if (Role == UserRole.SuperAdmin)
        {
            return true;
        }

        return RestaurantSlug == restaurantSlug;
    }
}
