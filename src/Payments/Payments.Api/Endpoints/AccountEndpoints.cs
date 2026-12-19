using Microsoft.AspNetCore.Mvc;
using Payments.Application;

namespace Payments.Api.Endpoints;

public static class AccountEndpoints
{
    private const string UserIdHeader = "X-User-Id";

    public static WebApplication MapAccountEndpoints(this WebApplication app)
    {
        app.MapPost("/accounts", async ([FromHeader(Name = UserIdHeader)] Guid userId,
                AccountService accountService, CancellationToken cancellationToken) =>
            {
                try
                {
                    var account = await accountService.CreateAsync(userId, cancellationToken);
                    if (account is null)
                        return Results.Problem(
                            statusCode: StatusCodes.Status409Conflict,
                            title: "Account already exists.",
                            detail: $"User {userId} already has an account.");

                    return Results.Created("/accounts/balance", AccountResponse.From(account));
                }
                catch (ArgumentException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid user id.",
                        detail: exception.Message);
                }
            })
            .WithSummary("Create an account for the user")
            .Produces<AccountResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        app.MapPost("/accounts/top-up", async ([FromHeader(Name = UserIdHeader)] Guid userId,
                TopUpRequest request, AccountService accountService, CancellationToken cancellationToken) =>
            {
                try
                {
                    var account = await accountService.TopUpAsync(userId, request.Amount, cancellationToken);
                    if (account is null)
                        return AccountNotFound(userId);

                    return Results.Ok(AccountResponse.From(account));
                }
                catch (ArgumentException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid amount.",
                        detail: exception.Message);
                }
            })
            .WithSummary("Top up the user's account")
            .Produces<AccountResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapGet("/accounts/balance", async ([FromHeader(Name = UserIdHeader)] Guid userId,
                AccountService accountService, CancellationToken cancellationToken) =>
            {
                var account = await accountService.FindAsync(userId, cancellationToken);
                if (account is null)
                    return AccountNotFound(userId);

                return Results.Ok(AccountResponse.From(account));
            })
            .WithSummary("Get the user's account balance")
            .Produces<AccountResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static IResult AccountNotFound(Guid userId)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Account not found.",
            detail: $"User {userId} has no account.");
    }
}
