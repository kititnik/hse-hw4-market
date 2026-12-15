using System.Text.Json;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Orders.Domain.Orders;

namespace Orders.Infrastructure;

public sealed class PaymentResultConsumer : BackgroundService
{
    private readonly IConsumer<string, string> _consumer;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly KafkaOptions _kafkaOptions;
    private readonly ILogger<PaymentResultConsumer> _logger;

    public PaymentResultConsumer(IConsumer<string, string> consumer, IServiceScopeFactory serviceScopeFactory,
        KafkaOptions kafkaOptions, ILogger<PaymentResultConsumer> logger)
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
        _consumer.Subscribe(_kafkaOptions.PaymentResultsTopic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                ConsumeResult<string, string>? result = null;
                try
                {
                    result = _consumer.Consume(stoppingToken);
                    var paymentCompleted = Deserialize(result.Message.Value);
                    if (paymentCompleted is not null)
                        await UpdateOrderStatusAsync(paymentCompleted, stoppingToken);

                    _consumer.Commit(result);
                }
                catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogError(exception, "Failed to handle payment result.");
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

    private async Task UpdateOrderStatusAsync(PaymentCompleted paymentCompleted, CancellationToken cancellationToken)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();

        var status = paymentCompleted.Succeeded ? OrderStatus.Finished : OrderStatus.Cancelled;
        await dbContext.Orders
            .Where(order => order.Id == paymentCompleted.OrderId && order.Status == OrderStatus.New)
            .ExecuteUpdateAsync(setters => setters.SetProperty(order => order.Status, status), cancellationToken);
    }

    private static PaymentCompleted? Deserialize(string value)
    {
        try
        {
            return JsonSerializer.Deserialize<PaymentCompleted>(value);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
