using OnDuty.Domain.Users;

namespace OnDuty.Application.Users;

public record UserAccount(Guid Id, string DisplayName, UserRole Role, UserStatus Status, bool EmailConfirmed, string? RestaurantSlug);
