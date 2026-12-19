namespace Orders.Domain.Orders;

public sealed class Order
{
    public const int MaxDescriptionLength = 500;

    public Guid Id { get; }
    public Guid UserId { get; }
    public decimal Amount { get; }
    public string Description { get; }
    public OrderStatus Status { get; }

    public Order(Guid id, Guid userId, decimal amount, string description, OrderStatus status)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Order id must not be empty.", nameof(id));
        if (userId == Guid.Empty)
            throw new ArgumentException("User id must not be empty.", nameof(userId));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        var trimmed = description.Trim();
        if (trimmed.Length > MaxDescriptionLength)
            throw new ArgumentException($"Description must not exceed {MaxDescriptionLength} characters.",
                nameof(description));

        Id = id;
        UserId = userId;
        Amount = amount;
        Description = trimmed;
        Status = status;
    }
}
