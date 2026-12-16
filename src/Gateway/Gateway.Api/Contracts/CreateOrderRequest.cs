namespace Gateway.Api.Contracts;

public sealed record CreateOrderRequest(decimal Amount, string Description);
