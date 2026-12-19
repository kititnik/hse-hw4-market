namespace Gateway.Api.Contracts;

public sealed record OrderResponse(Guid Id, Guid UserId, decimal Amount, string Description, string Status);
