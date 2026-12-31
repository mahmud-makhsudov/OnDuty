using Mediator;
using OnDuty.Application.Core;
using OnDuty.Application.Interfaces;
using OnDuty.Application.Users.DTOs;
using OnDuty.Domain.Users;

namespace OnDuty.Application.Users.Queries;

public record GetCurrentUserQuery(Guid UserId) : IQuery<Result<CurrentUserDto>>;

public class GetCurrentUserHandler(IUserAccounts userAccounts) : IQueryHandler<GetCurrentUserQuery, Result<CurrentUserDto>>
{
    public async ValueTask<Result<CurrentUserDto>> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        var user = await userAccounts.FindByIdAsync(query.UserId, cancellationToken);

        return user is null || user.Status != UserStatus.Approved
            ? Result<CurrentUserDto>.Failure(new Error(ErrorKind.Unauthorized, "Sign in to see who's on duty."))
            : Result<CurrentUserDto>.Success(new CurrentUserDto(user.DisplayName, user.Role, user.RestaurantSlug));
    }
}
