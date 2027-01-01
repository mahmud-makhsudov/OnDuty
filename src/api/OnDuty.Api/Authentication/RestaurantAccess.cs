using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using OnDuty.Application.Interfaces;

namespace OnDuty.Api.Authentication;

public class RestaurantAccessRequirement : IAuthorizationRequirement
{
    public const string PolicyName = "RestaurantAccess";
}

public class RestaurantAccessHandler(IUserAccounts userAccounts) : AuthorizationHandler<RestaurantAccessRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, RestaurantAccessRequirement requirement)
    {
        if (context.Resource is not HttpContext httpContext)
        {
            return;
        }

        if (httpContext.GetRouteValue("slug") is not string slug)
        {
            return;
        }

        if (!Guid.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return;
        }

        var account = await userAccounts.FindByIdAsync(userId, httpContext.RequestAborted);

        if (account is not null && account.CanSee(slug))
        {
            context.Succeed(requirement);
        }
    }
}
