using OnDuty.Domain.Users;

namespace OnDuty.Application.Users.DTOs;

public record CurrentUserDto(string DisplayName, UserRole Role, string? RestaurantSlug);
