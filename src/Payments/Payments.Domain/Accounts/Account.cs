namespace Payments.Domain.Accounts;

public sealed class Account
{
    public Guid UserId { get; }
    public decimal Balance { get; }

    public Account(Guid userId, decimal balance)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User id must not be empty.", nameof(userId));
        ArgumentOutOfRangeException.ThrowIfNegative(balance);

        UserId = userId;
        Balance = balance;
    }
}
