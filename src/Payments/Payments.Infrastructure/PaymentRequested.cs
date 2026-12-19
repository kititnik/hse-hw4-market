namespace Payments.Infrastructure;

public sealed record PaymentRequested(Guid OrderId, Guid UserId, decimal Amount);
