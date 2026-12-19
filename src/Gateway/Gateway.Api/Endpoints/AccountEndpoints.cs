using Gateway.Api.Clients;
using Gateway.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Api.Endpoints;

public static class AccountEndpoints
{
    public static WebApplication MapAccountEndpoints(this WebApplication app)
    {
        app.MapPost("/accounts", async ([FromHeader(Name = UserIdHeader.Name)] Guid userId,
                PaymentsClient paymentsClient, CancellationToken cancellationToken) =>
            {
                var account = await paymentsClient.CreateAccountAsync(userId, cancellationToken);

                return Results.Created("/accounts/balance", account);
            })
            .WithSummary("Create an account for the user")
            .Produces<AccountResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        app.MapPost("/accounts/top-up", async ([FromHeader(Name = UserIdHeader.Name)] Guid userId,
                TopUpRequest request, PaymentsClient paymentsClient, CancellationToken cancellationToken) =>
            {
                return Results.Ok(await paymentsClient.TopUpAsync(userId, request, cancellationToken));
            })
            .WithSummary("Top up the user's account")
            .Produces<AccountResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        app.MapGet("/accounts/balance", async ([FromHeader(Name = UserIdHeader.Name)] Guid userId,
                PaymentsClient paymentsClient, CancellationToken cancellationToken) =>
            {
                return Results.Ok(await paymentsClient.GetBalanceAsync(userId, cancellationToken));
            })
            .WithSummary("Get the user's account balance")
            .Produces<AccountResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return app;
    }
}
