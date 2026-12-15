using Orders.Domain.Orders;

namespace Orders.Application;

public sealed class OrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        ArgumentNullException.ThrowIfNull(orderRepository);

        _orderRepository = orderRepository;
    }

    public async Task<Order> CreateAsync(Guid userId, decimal amount, string description,
        CancellationToken cancellationToken)
    {
        var order = new Order(Guid.NewGuid(), userId, amount, description, OrderStatus.New);

        await _orderRepository.AddAsync(order, cancellationToken);

        return order;
    }

    public Task<IReadOnlyList<Order>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _orderRepository.ListByUserAsync(userId, cancellationToken);
    }

    public Task<Order?> FindAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        return _orderRepository.FindAsync(id, userId, cancellationToken);
    }
}
