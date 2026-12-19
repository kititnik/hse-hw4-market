namespace Payments.Infrastructure;

public sealed class InboxMessage
{
    public Guid OrderId { get; }
    public Guid UserId { get; }
    public decimal Amount { get; }
    public bool IsProcessed { get; }

    public InboxMessage(Guid orderId, Guid userId, decimal amount, bool isProcessed)
    {
        OrderId = orderId;
        UserId = userId;
        Amount = amount;
        IsProcessed = isProcessed;
    }
}
