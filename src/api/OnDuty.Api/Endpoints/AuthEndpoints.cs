using System.Security.Claims;
using Mediator;
using Microsoft.AspNetCore.Identity;
using OnDuty.Application.Users.Commands;
using OnDuty.Application.Users.Queries;
using OnDuty.Persistence.Users;

namespace OnDuty.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/sign-in", SignInAsync);
        app.MapPost("/api/auth/sign-out", SignOutAsync);
        app.MapGet("/api/auth/me", GetCurrentUserAsync).RequireAuthorization();
    }

    private static async Task<IResult> SignInAsync(SignInCommand command, SignInManager<AppUser> signInManager, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return result.Error!.ToProblem();
        }

        var user = await signInManager.UserManager.FindByIdAsync(result.Value.Id.ToString());

        await signInManager.SignInAsync(user!, isPersistent: true);

        return Results.NoContent();
    }

    private static async Task<IResult> SignOutAsync(SignInManager<AppUser> signInManager)
    {
        await signInManager.SignOutAsync();

        return Results.NoContent();
    }

    private static async Task<IResult> GetCurrentUserAsync(ClaimsPrincipal user, IMediator mediator, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await mediator.Send(new GetCurrentUserQuery(userId), cancellationToken);

        return result.IsSuccess ? Results.Ok(result.Value) : result.Error!.ToProblem();
    }
}
