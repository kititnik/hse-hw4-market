using Orders.Domain.Orders;

namespace Orders.Api;

public sealed record OrderResponse(Guid Id, Guid UserId, decimal Amount, string Description, string Status)
{
    public static OrderResponse From(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        return new OrderResponse(order.Id, order.UserId, order.Amount, order.Description,
            order.Status.ToString().ToUpperInvariant());
    }
}
