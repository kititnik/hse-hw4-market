namespace Payments.Domain.Accounts;

public interface IAccountRepository
{
    Task<bool> TryAddAsync(Account account, CancellationToken cancellationToken);
    Task<bool> TopUpAsync(Guid userId, decimal amount, CancellationToken cancellationToken);
    Task<Account?> FindAsync(Guid userId, CancellationToken cancellationToken);
}
