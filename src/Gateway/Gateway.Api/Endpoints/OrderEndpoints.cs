using Gateway.Api.Clients;
using Gateway.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Api.Endpoints;

public static class OrderEndpoints
{
    public static WebApplication MapOrderEndpoints(this WebApplication app)
    {
        app.MapPost("/orders", async ([FromHeader(Name = UserIdHeader.Name)] Guid userId,
                CreateOrderRequest request, OrdersClient ordersClient, CancellationToken cancellationToken) =>
            {
                var order = await ordersClient.CreateAsync(userId, request, cancellationToken);

                return Results.Created($"/orders/{order.Id}", order);
            })
            .WithSummary("Create an order and start its payment")
            .Produces<OrderResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        app.MapGet("/orders", async ([FromHeader(Name = UserIdHeader.Name)] Guid userId,
                OrdersClient ordersClient, CancellationToken cancellationToken) =>
            {
                return Results.Ok(await ordersClient.ListAsync(userId, cancellationToken));
            })
            .WithSummary("List the user's orders")
            .Produces<IReadOnlyList<OrderResponse>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        app.MapGet("/orders/{id:guid}", async ([FromHeader(Name = UserIdHeader.Name)] Guid userId, Guid id,
                OrdersClient ordersClient, CancellationToken cancellationToken) =>
            {
                return Results.Ok(await ordersClient.GetAsync(userId, id, cancellationToken));
            })
            .WithSummary("Get the user's order with its status")
            .Produces<OrderResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return app;
    }
}
