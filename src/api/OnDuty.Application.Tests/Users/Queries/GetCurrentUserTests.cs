using OnDuty.Application.Core;
using OnDuty.Application.Interfaces;
using OnDuty.Application.Users;
using OnDuty.Application.Users.DTOs;
using OnDuty.Application.Users.Queries;
using OnDuty.Domain.Users;

namespace OnDuty.Application.Tests.Users.Queries;

public class GetCurrentUserTests
{
    private static readonly UserAccount _approved = new(
        Guid.NewGuid(),
        "Maya Chen",
        UserRole.Staff,
        UserStatus.Approved,
        EmailConfirmed: true,
        "demo-kitchen");

    [Fact]
    public async Task Approved_user_gets_name_role_and_restaurant()
    {
        var result = await AskAsync(_approved, _approved.Id);

        Assert.Equal(new CurrentUserDto("Maya Chen", UserRole.Staff, "demo-kitchen"), result.Value);
    }

    [Theory]
    [InlineData(UserStatus.PendingApproval)]
    [InlineData(UserStatus.Removed)]
    public async Task User_who_is_not_approved_has_to_sign_in(UserStatus status)
    {
        var result = await AskAsync(_approved with { Status = status }, _approved.Id);

        AssertHasToSignIn(result);
    }

    [Fact]
    public async Task User_who_does_not_exist_has_to_sign_in()
    {
        var result = await AskAsync(_approved, Guid.NewGuid());

        AssertHasToSignIn(result);
    }

    private static async Task<Result<CurrentUserDto>> AskAsync(UserAccount account, Guid userId)
    {
        var handler = new GetCurrentUserHandler(new FakeUserAccounts(account));

        return await handler.Handle(new GetCurrentUserQuery(userId), CancellationToken.None);
    }

    private static void AssertHasToSignIn(Result<CurrentUserDto> result)
    {
        Assert.False(result.IsSuccess);
        Assert.Equal(new Error(ErrorKind.Unauthorized, "Sign in to see who's on duty."), result.Error);
    }

    /// <summary>Knows one account and returns it only for its own ID.</summary>
    private class FakeUserAccounts(UserAccount account) : IUserAccounts
    {
        public Task<UserAccount?> FindByCredentialsAsync(string email, string password, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(id == account.Id ? account : null);
    }
}
