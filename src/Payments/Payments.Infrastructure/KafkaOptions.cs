namespace Payments.Infrastructure;

public sealed class KafkaOptions
{
    public const string SectionName = "Kafka";

    public string BootstrapServers { get; init; } = string.Empty;
    public string GroupId { get; init; } = string.Empty;
    public string PaymentRequestsTopic { get; init; } = string.Empty;
    public string PaymentResultsTopic { get; init; } = string.Empty;
}
