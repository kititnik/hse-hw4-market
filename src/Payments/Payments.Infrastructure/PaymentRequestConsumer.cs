using System.Text.Json;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Payments.Infrastructure;

public sealed class PaymentRequestConsumer : BackgroundService
{
    private readonly IConsumer<string, string> _consumer;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly KafkaOptions _kafkaOptions;
    private readonly ILogger<PaymentRequestConsumer> _logger;

    public PaymentRequestConsumer(IConsumer<string, string> consumer, IServiceScopeFactory serviceScopeFactory,
        KafkaOptions kafkaOptions, ILogger<PaymentRequestConsumer> logger)
    {
        ArgumentNullException.ThrowIfNull(consumer);
        ArgumentNullException.ThrowIfNull(serviceScopeFactory);
        ArgumentNullException.ThrowIfNull(kafkaOptions);
        ArgumentNullException.ThrowIfNull(logger);

        _consumer = consumer;
        _serviceScopeFactory = serviceScopeFactory;
        _kafkaOptions = kafkaOptions;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.Run(() => ConsumeAsync(stoppingToken), stoppingToken);
    }

    private async Task ConsumeAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe(_kafkaOptions.PaymentRequestsTopic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                ConsumeResult<string, string>? result = null;
                try
                {
                    result = _consumer.Consume(stoppingToken);
                    var request = Deserialize(result.Message.Value);
                    if (request is not null)
                        await SaveToInboxAsync(request, stoppingToken);

                    _consumer.Commit(result);
                }
                catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogError(exception, "Failed to handle payment request.");
                    if (result is not null)
                        _consumer.Seek(result.TopicPartitionOffset);

                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
            }
        }
        finally
        {
            _consumer.Close();
        }
    }

    private async Task SaveToInboxAsync(PaymentRequested request, CancellationToken cancellationToken)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();

        dbContext.InboxMessages.Add(new InboxMessage(request.OrderId, request.UserId, request.Amount, false));
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            _logger.LogInformation("Duplicate payment request for order {OrderId} skipped.", request.OrderId);
        }
    }

    private static PaymentRequested? Deserialize(string value)
    {
        try
        {
            return JsonSerializer.Deserialize<PaymentRequested>(value);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
