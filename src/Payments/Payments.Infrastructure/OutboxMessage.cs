namespace Payments.Infrastructure;

public sealed class OutboxMessage
{
    public Guid Id { get; }
    public string Payload { get; }
    public bool IsSent { get; }

    public OutboxMessage(Guid id, string payload, bool isSent)
    {
        Id = id;
        Payload = payload;
        IsSent = isSent;
    }
}
