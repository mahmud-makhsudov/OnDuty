using System.Security.Claims;
using Mediator;
using OnDuty.Application.Restaurants.Queries;

namespace OnDuty.Api.Endpoints;

public static class RestaurantEndpoints
{
    public static void MapRestaurantEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/restaurants", GetRestaurantsAsync).RequireAuthorization();
    }

    private static async Task<IResult> GetRestaurantsAsync(ClaimsPrincipal user, IMediator mediator, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await mediator.Send(new GetRestaurantsQuery(userId), cancellationToken);

        return result.IsSuccess ? Results.Ok(result.Value) : result.Error!.ToProblem();
    }
}
