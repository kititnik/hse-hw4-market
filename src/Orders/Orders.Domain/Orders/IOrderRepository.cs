namespace Orders.Domain.Orders;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken);
    Task<IReadOnlyList<Order>> ListByUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<Order?> FindAsync(Guid id, Guid userId, CancellationToken cancellationToken);
}
