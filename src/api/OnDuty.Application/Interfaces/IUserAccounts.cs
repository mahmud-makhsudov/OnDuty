using OnDuty.Application.Users;

namespace OnDuty.Application.Interfaces;

public interface IUserAccounts
{
    Task<UserAccount?> FindByCredentialsAsync(string email, string password, CancellationToken cancellationToken);

    Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
}
