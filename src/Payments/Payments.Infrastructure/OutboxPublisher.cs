using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Payments.Infrastructure;

public sealed class OutboxPublisher : BackgroundService
{
    private readonly IProducer<string, string> _producer;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly KafkaOptions _kafkaOptions;
    private readonly ILogger<OutboxPublisher> _logger;

    public OutboxPublisher(IProducer<string, string> producer, IServiceScopeFactory serviceScopeFactory,
        KafkaOptions kafkaOptions, ILogger<OutboxPublisher> logger)
    {
        ArgumentNullException.ThrowIfNull(producer);
        ArgumentNullException.ThrowIfNull(serviceScopeFactory);
        ArgumentNullException.ThrowIfNull(kafkaOptions);
        ArgumentNullException.ThrowIfNull(logger);

        _producer = producer;
        _serviceScopeFactory = serviceScopeFactory;
        _kafkaOptions = kafkaOptions;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PublishAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(exception, "Failed to publish outbox.");
            }

            await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
        }
    }

    private async Task PublishAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();

        var messages = await dbContext.OutboxMessages
            .AsNoTracking()
            .Where(message => !message.IsSent)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            await _producer.ProduceAsync(_kafkaOptions.PaymentResultsTopic,
                new Message<string, string> { Key = message.Id.ToString(), Value = message.Payload },
                cancellationToken);

            await dbContext.OutboxMessages
                .Where(m => m.Id == message.Id)
                .ExecuteUpdateAsync(setters => setters.SetProperty(m => m.IsSent, true), cancellationToken);
        }
    }
}
