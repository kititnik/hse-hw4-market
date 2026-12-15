using Microsoft.EntityFrameworkCore;
using Orders.Domain.Orders;

namespace Orders.Infrastructure;

public sealed class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders
    {
        get { return Set<Order>(); }
    }

    public DbSet<OutboxMessage> OutboxMessages
    {
        get { return Set<OutboxMessage>(); }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(order =>
        {
            order.HasKey(o => o.Id);
            order.Property(o => o.UserId);
            order.Property(o => o.Amount);
            order.Property(o => o.Description).HasMaxLength(Order.MaxDescriptionLength);
            order.Property(o => o.Status).HasConversion<string>();
            order.HasIndex(o => o.UserId);
        });

        modelBuilder.Entity<OutboxMessage>(message =>
        {
            message.HasKey(m => m.Id);
            message.Property(m => m.Payload);
            message.Property(m => m.IsSent);
        });
    }
}
