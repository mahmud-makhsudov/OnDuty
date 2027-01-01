using OnDuty.Application.Interfaces;
using OnDuty.Application.Users;

namespace OnDuty.Application.Tests.Support;

/// <summary>Knows one account and returns it only for its own ID.</summary>
public class FakeUserAccounts(UserAccount account) : IUserAccounts
{
    public Task<UserAccount?> FindByCredentialsAsync(string email, string password, CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(id == account.Id ? account : null);
}
