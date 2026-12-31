using Microsoft.AspNetCore.Identity;
using OnDuty.Domain.Users;

namespace OnDuty.Persistence.Users;

public class AppUser : IdentityUser<Guid>
{
    public const int MaxDisplayNameLength = 100;

    public AppUser(string email, string displayName, UserRole role, Guid? restaurantId)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("A user needs an email address.", nameof(email));
        }

        if (!Enum.IsDefined(role))
        {
            throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown role.");
        }

        if ((role == UserRole.SuperAdmin) != (restaurantId is null))
        {
            throw new ArgumentException("Staff and admins need a restaurant, and a SuperAdmin can't have one.", nameof(restaurantId));
        }

        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("The restaurant ID can't be empty.", nameof(restaurantId));
        }

        var trimmedEmail = email.Trim();

        Id = Guid.NewGuid();
        Email = trimmedEmail;
        UserName = trimmedEmail;
        DisplayName = ValidatedDisplayName(displayName);
        RestaurantId = restaurantId;
        Role = role;
        Status = role == UserRole.Staff ? UserStatus.PendingApproval : UserStatus.Approved;
    }

    public Guid? RestaurantId { get; private set; }

    public string DisplayName { get; private set; }

    public UserRole Role { get; private set; }

    public UserStatus Status { get; private set; }

    public void Approve()
    {
        if (Status != UserStatus.PendingApproval)
        {
            throw new InvalidOperationException("Only a user who is waiting for approval can be approved.");
        }

        Status = UserStatus.Approved;
    }

    private static string ValidatedDisplayName(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("A user needs a display name.", nameof(displayName));
        }

        var trimmed = displayName.Trim();

        if (trimmed.Length > MaxDisplayNameLength)
        {
            throw new ArgumentException($"A user's display name can't be longer than {MaxDisplayNameLength} characters.", nameof(displayName));
        }

        return trimmed;
    }
}
