using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Payments.Infrastructure;

public sealed class InboxProcessor : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<InboxProcessor> _logger;

    public InboxProcessor(IServiceScopeFactory serviceScopeFactory, ILogger<InboxProcessor> logger)
    {
        ArgumentNullException.ThrowIfNull(serviceScopeFactory);
        ArgumentNullException.ThrowIfNull(logger);

        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(exception, "Failed to process inbox.");
            }

            await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
        }
    }

    private async Task ProcessAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();

        var messages = await dbContext.InboxMessages
            .AsNoTracking()
            .Where(message => !message.IsProcessed)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
            await ProcessMessageAsync(dbContext, message, cancellationToken);
    }

    private static async Task ProcessMessageAsync(PaymentsDbContext dbContext, InboxMessage message,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var claimed = await dbContext.InboxMessages
            .Where(m => m.OrderId == message.OrderId && !m.IsProcessed)
            .ExecuteUpdateAsync(setters => setters.SetProperty(m => m.IsProcessed, true), cancellationToken);
        if (claimed == 0)
            return;

        var debited = await dbContext.Accounts
            .Where(account => account.UserId == message.UserId && account.Balance >= message.Amount)
            .ExecuteUpdateAsync(setters => setters.SetProperty(account => account.Balance,
                account => account.Balance - message.Amount), cancellationToken);

        var payload = JsonSerializer.Serialize(new PaymentCompleted(message.OrderId, debited == 1));
        dbContext.OutboxMessages.Add(new OutboxMessage(message.OrderId, payload, false));
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}
