namespace Orders.Infrastructure;

public sealed record PaymentCompleted(Guid OrderId, bool Succeeded);
