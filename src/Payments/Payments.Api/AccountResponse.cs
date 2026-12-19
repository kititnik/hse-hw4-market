using Payments.Domain.Accounts;

namespace Payments.Api;

public sealed record AccountResponse(Guid UserId, decimal Balance)
{
    public static AccountResponse From(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        return new AccountResponse(account.UserId, account.Balance);
    }
}
