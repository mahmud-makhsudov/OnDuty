using Mediator;
using Microsoft.EntityFrameworkCore;
using OnDuty.Application.Core;
using OnDuty.Application.Interfaces;
using OnDuty.Application.Restaurants.DTOs;
using OnDuty.Domain.Users;

namespace OnDuty.Application.Restaurants.Queries;

public record GetRestaurantsQuery(Guid UserId) : IQuery<Result<IReadOnlyList<RestaurantDto>>>;

public class GetRestaurantsHandler(IUserAccounts userAccounts, IAppDbContext context)
    : IQueryHandler<GetRestaurantsQuery, Result<IReadOnlyList<RestaurantDto>>>
{
    public async ValueTask<Result<IReadOnlyList<RestaurantDto>>> Handle(GetRestaurantsQuery query, CancellationToken cancellationToken)
    {
        var user = await userAccounts.FindByIdAsync(query.UserId, cancellationToken);

        if (user is null || user.Status != UserStatus.Approved || user.Role != UserRole.SuperAdmin)
        {
            return Result<IReadOnlyList<RestaurantDto>>.Failure(
                new Error(ErrorKind.Forbidden, "Only a SuperAdmin can see all restaurants."));
        }

        var restaurants = await context.Restaurants
            .OrderBy(restaurant => restaurant.Name)
            .Select(restaurant => new RestaurantDto(restaurant.Name, restaurant.Slug))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<RestaurantDto>>.Success(restaurants);
    }
}
