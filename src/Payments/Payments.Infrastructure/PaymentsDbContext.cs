using Microsoft.EntityFrameworkCore;
using Payments.Domain.Accounts;

namespace Payments.Infrastructure;

public sealed class PaymentsDbContext : DbContext
{
    public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : base(options)
    {
    }

    public DbSet<Account> Accounts
    {
        get { return Set<Account>(); }
    }

    public DbSet<InboxMessage> InboxMessages
    {
        get { return Set<InboxMessage>(); }
    }

    public DbSet<OutboxMessage> OutboxMessages
    {
        get { return Set<OutboxMessage>(); }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(account =>
        {
            account.HasKey(a => a.UserId);
            account.Property(a => a.Balance);
        });

        modelBuilder.Entity<InboxMessage>(message =>
        {
            message.HasKey(m => m.OrderId);
            message.Property(m => m.UserId);
            message.Property(m => m.Amount);
            message.Property(m => m.IsProcessed);
        });

        modelBuilder.Entity<OutboxMessage>(message =>
        {
            message.HasKey(m => m.Id);
            message.Property(m => m.Payload);
            message.Property(m => m.IsSent);
        });
    }
}
