using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Payments.Api.Endpoints;
using Payments.Application;
using Payments.Domain.Accounts;
using Payments.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Payments")
                       ?? throw new InvalidOperationException("Connection string 'Payments' is not configured.");
var kafkaOptions = builder.Configuration.GetSection(KafkaOptions.SectionName).Get<KafkaOptions>()
                   ?? throw new InvalidOperationException("Section 'Kafka' is not configured.");

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PaymentsDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IAccountRepository, EfAccountRepository>();
builder.Services.AddScoped<AccountService>();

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
builder.Services.AddHostedService<PaymentRequestConsumer>();
builder.Services.AddHostedService<InboxProcessor>();
builder.Services.AddHostedService<OutboxPublisher>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<PaymentsDbContext>().Database.EnsureCreated();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI();

app.MapAccountEndpoints();

app.Run();
