using Microsoft.AspNetCore.Mvc;
using Orders.Application;

namespace Orders.Api.Endpoints;

public static class OrderEndpoints
{
    private const string UserIdHeader = "X-User-Id";

    public static WebApplication MapOrderEndpoints(this WebApplication app)
    {
        app.MapPost("/orders", async ([FromHeader(Name = UserIdHeader)] Guid userId, CreateOrderRequest request,
                OrderService orderService, CancellationToken cancellationToken) =>
            {
                try
                {
                    var order = await orderService.CreateAsync(userId, request.Amount, request.Description,
                        cancellationToken);

                    return Results.Created($"/orders/{order.Id}", OrderResponse.From(order));
                }
                catch (ArgumentException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid order.",
                        detail: exception.Message);
                }
            })
            .WithSummary("Create an order and start its payment")
            .Produces<OrderResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        app.MapGet("/orders", async ([FromHeader(Name = UserIdHeader)] Guid userId, OrderService orderService,
                CancellationToken cancellationToken) =>
            {
                var orders = await orderService.ListAsync(userId, cancellationToken);

                return Results.Ok(orders.Select(OrderResponse.From));
            })
            .WithSummary("List the user's orders")
            .Produces<IEnumerable<OrderResponse>>();

        app.MapGet("/orders/{id:guid}", async ([FromHeader(Name = UserIdHeader)] Guid userId, Guid id,
                OrderService orderService, CancellationToken cancellationToken) =>
            {
                var order = await orderService.FindAsync(id, userId, cancellationToken);
                if (order is null)
                    return Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Order not found.",
                        detail: $"Order {id} does not exist.");

                return Results.Ok(OrderResponse.From(order));
            })
            .WithSummary("Get the user's order with its status")
            .Produces<OrderResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
