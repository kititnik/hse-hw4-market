namespace Gateway.Api.Contracts;

public sealed record AccountResponse(Guid UserId, decimal Balance);
