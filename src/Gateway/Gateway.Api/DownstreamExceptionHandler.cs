using Gateway.Api.Clients;
using Microsoft.AspNetCore.Diagnostics;

namespace Gateway.Api;

public sealed class DownstreamExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public DownstreamExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        ArgumentNullException.ThrowIfNull(problemDetailsService);

        _problemDetailsService = problemDetailsService;
    }

    public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not DownstreamException downstreamException)
            return ValueTask.FromResult(false);

        httpContext.Response.StatusCode = downstreamException.StatusCode;

        return _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails =
            {
                Status = downstreamException.StatusCode,
                Title = downstreamException.Title,
                Detail = downstreamException.Detail
            }
        });
    }
}
