using Microsoft.EntityFrameworkCore;
using Npgsql;
using Payments.Domain.Accounts;

namespace Payments.Infrastructure;

public sealed class EfAccountRepository : IAccountRepository
{
    private readonly PaymentsDbContext _dbContext;

    public EfAccountRepository(PaymentsDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task<bool> TryAddAsync(Account account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);

        _dbContext.Accounts.Add(account);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return false;
        }
    }

    public async Task<bool> TopUpAsync(Guid userId, decimal amount, CancellationToken cancellationToken)
    {
        var updated = await _dbContext.Accounts
            .Where(account => account.UserId == userId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(account => account.Balance,
                account => account.Balance + amount), cancellationToken);

        return updated == 1;
    }

    public Task<Account?> FindAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _dbContext.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(account => account.UserId == userId, cancellationToken);
    }
}
