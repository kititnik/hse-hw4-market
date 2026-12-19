using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Orders.Domain.Orders;

namespace Orders.Infrastructure;

public sealed class EfOrderRepository : IOrderRepository
{
    private readonly OrdersDbContext _dbContext;

    public EfOrderRepository(OrdersDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);

        var payload = JsonSerializer.Serialize(new PaymentRequested(order.Id, order.UserId, order.Amount));
        _dbContext.Orders.Add(order);
        _dbContext.OutboxMessages.Add(new OutboxMessage(order.Id, payload, false));
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> ListByUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Orders
            .AsNoTracking()
            .Where(order => order.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public Task<Order?> FindAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        return _dbContext.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(order => order.Id == id && order.UserId == userId, cancellationToken);
    }
}
