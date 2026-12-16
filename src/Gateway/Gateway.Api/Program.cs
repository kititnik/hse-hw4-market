using Gateway.Api;
using Gateway.Api.Clients;
using Gateway.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var paymentsBaseUrl = builder.Configuration["Payments:BaseUrl"]
                      ?? throw new InvalidOperationException("Setting 'Payments:BaseUrl' is not configured.");
var ordersBaseUrl = builder.Configuration["Orders:BaseUrl"]
                    ?? throw new InvalidOperationException("Setting 'Orders:BaseUrl' is not configured.");

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DownstreamExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<PaymentsClient>(client => client.BaseAddress = new Uri(paymentsBaseUrl));
builder.Services.AddHttpClient<OrdersClient>(client => client.BaseAddress = new Uri(ordersBaseUrl));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI();

app.MapAccountEndpoints();
app.MapOrderEndpoints();

app.Run();
