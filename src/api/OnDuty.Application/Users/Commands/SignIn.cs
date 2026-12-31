using Mediator;
using OnDuty.Application.Core;
using OnDuty.Application.Interfaces;
using OnDuty.Domain.Users;

namespace OnDuty.Application.Users.Commands;

public record SignInCommand(string Email, string Password) : ICommand<Result<UserAccount>>;

public class SignInHandler(IUserAccounts userAccounts) : ICommandHandler<SignInCommand, Result<UserAccount>>
{
    public async ValueTask<Result<UserAccount>> Handle(SignInCommand command, CancellationToken cancellationToken)
    {
        var account = await userAccounts.FindByCredentialsAsync(command.Email, command.Password, cancellationToken);

        if (account is null)
        {
            return Result<UserAccount>.Failure(new Error(ErrorKind.Unauthorized, "The email or password is wrong."));
        }

        if (account.Status == UserStatus.Removed)
        {
            return Result<UserAccount>.Failure(new Error(ErrorKind.Forbidden, "You no longer have access. Ask an admin."));
        }

        if (!account.EmailConfirmed)
        {
            return Result<UserAccount>.Failure(new Error(ErrorKind.Forbidden, "Check your email to verify your account."));
        }

        if (account.Status == UserStatus.PendingApproval)
        {
            return Result<UserAccount>.Failure(new Error(ErrorKind.Forbidden, "Your account is waiting for approval by an admin."));
        }

        return Result<UserAccount>.Success(account);
    }
}
