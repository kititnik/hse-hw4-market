namespace Orders.Api;

public sealed record CreateOrderRequest(decimal Amount, string Description);
