namespace Payments.Infrastructure;

public sealed record PaymentCompleted(Guid OrderId, bool Succeeded);
