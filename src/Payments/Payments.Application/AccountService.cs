using Payments.Domain.Accounts;

namespace Payments.Application;

public sealed class AccountService
{
    private readonly IAccountRepository _accountRepository;

    public AccountService(IAccountRepository accountRepository)
    {
        ArgumentNullException.ThrowIfNull(accountRepository);

        _accountRepository = accountRepository;
    }

    public async Task<Account?> CreateAsync(Guid userId, CancellationToken cancellationToken)
    {
        var account = new Account(userId, 0);

        return await _accountRepository.TryAddAsync(account, cancellationToken) ? account : null;
    }

    public async Task<Account?> TopUpAsync(Guid userId, decimal amount, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        if (!await _accountRepository.TopUpAsync(userId, amount, cancellationToken))
            return null;

        return await _accountRepository.FindAsync(userId, cancellationToken);
    }

    public Task<Account?> FindAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _accountRepository.FindAsync(userId, cancellationToken);
    }
}
