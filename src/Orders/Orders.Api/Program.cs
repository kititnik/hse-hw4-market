using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Orders.Api.Endpoints;
using Orders.Application;
using Orders.Domain.Orders;
using Orders.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Orders")
                       ?? throw new InvalidOperationException("Connection string 'Orders' is not configured.");
var kafkaOptions = builder.Configuration.GetSection(KafkaOptions.SectionName).Get<KafkaOptions>()
                   ?? throw new InvalidOperationException("Section 'Kafka' is not configured.");

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<OrdersDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<OrderService>();

builder.Services.AddSingleton(kafkaOptions);
builder.Services.AddSingleton(new ProducerBuilder<string, string>(new ProducerConfig
{
    BootstrapServers = kafkaOptions.BootstrapServers
}).Build());
builder.Services.AddSingleton(new ConsumerBuilder<string, string>(new ConsumerConfig
{
    BootstrapServers = kafkaOptions.BootstrapServers,
    GroupId = kafkaOptions.GroupId,
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoCommit = false
}).Build());
builder.Services.AddHostedService<PaymentResultConsumer>();
builder.Services.AddHostedService<OutboxPublisher>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<OrdersDbContext>().Database.EnsureCreated();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI();

app.MapOrderEndpoints();

app.Run();
