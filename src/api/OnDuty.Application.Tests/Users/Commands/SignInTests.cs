using OnDuty.Application.Core;
using OnDuty.Application.Interfaces;
using OnDuty.Application.Users;
using OnDuty.Application.Users.Commands;
using OnDuty.Domain.Users;

namespace OnDuty.Application.Tests.Users.Commands;

public class SignInTests
{
    private const string Email = "maya@example.com";
    private const string Password = "correct-password";

    private static readonly UserAccount _approved = new(
        Guid.NewGuid(),
        "Maya Chen",
        UserRole.Staff,
        UserStatus.Approved,
        EmailConfirmed: true,
        "demo-kitchen");

    [Fact]
    public async Task Approved_user_with_a_verified_email_signs_in()
    {
        var result = await SignInAsync(_approved);

        Assert.True(result.IsSuccess);
        Assert.Equal(_approved, result.Value);
    }

    [Theory]
    [InlineData(Email, "wrong-password")]
    [InlineData("nobody@example.com", Password)]
    public async Task Wrong_email_and_wrong_password_give_the_same_answer(string email, string password)
    {
        var result = await SignInAsync(_approved, email, password);

        AssertRefused(result, ErrorKind.Unauthorized, "The email or password is wrong.");
    }

    [Fact]
    public async Task Removed_user_is_refused()
    {
        var result = await SignInAsync(_approved with { Status = UserStatus.Removed });

        AssertRefused(result, ErrorKind.Forbidden, "You no longer have access. Ask an admin.");
    }

    [Fact]
    public async Task User_without_a_verified_email_is_refused()
    {
        var result = await SignInAsync(_approved with { EmailConfirmed = false });

        AssertRefused(result, ErrorKind.Forbidden, "Check your email to verify your account.");
    }

    [Fact]
    public async Task User_waiting_for_approval_is_refused()
    {
        var result = await SignInAsync(_approved with { Status = UserStatus.PendingApproval });

        AssertRefused(result, ErrorKind.Forbidden, "Your account is waiting for approval by an admin.");
    }

    [Fact]
    public async Task Removed_user_is_not_asked_to_verify_the_email()
    {
        var result = await SignInAsync(_approved with { Status = UserStatus.Removed, EmailConfirmed = false });

        AssertRefused(result, ErrorKind.Forbidden, "You no longer have access. Ask an admin.");
    }

    [Fact]
    public async Task New_user_is_asked_to_verify_the_email_before_waiting_for_approval()
    {
        var result = await SignInAsync(_approved with { Status = UserStatus.PendingApproval, EmailConfirmed = false });

        AssertRefused(result, ErrorKind.Forbidden, "Check your email to verify your account.");
    }

    private static async Task<Result<UserAccount>> SignInAsync(
        UserAccount account,
        string email = Email,
        string password = Password)
    {
        var handler = new SignInHandler(new FakeUserAccounts(account));

        return await handler.Handle(new SignInCommand(email, password), CancellationToken.None);
    }

    private static void AssertRefused(Result<UserAccount> result, ErrorKind kind, string message)
    {
        Assert.False(result.IsSuccess);
        Assert.Equal(new Error(kind, message), result.Error);
    }

    /// <summary>Knows one account and returns it only for the right email and password.</summary>
    private class FakeUserAccounts(UserAccount account) : IUserAccounts
    {
        public Task<UserAccount?> FindByCredentialsAsync(string email, string password, CancellationToken cancellationToken) =>
            Task.FromResult(email == Email && password == Password ? account : null);

        public Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
