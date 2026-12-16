using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Api.Clients;

public abstract class ServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly string _serviceName;

    protected ServiceClient(HttpClient httpClient, string serviceName)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceName);

        _httpClient = httpClient;
        _serviceName = serviceName;
    }

    protected async Task<T> SendAsync<T>(HttpMethod method, string path, Guid userId, object? body,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path);
        request.Headers.Add(UserIdHeader.Name, userId.ToString());
        if (body is not null)
            request.Content = JsonContent.Create(body);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new DownstreamException(StatusCodes.Status503ServiceUnavailable,
                $"{_serviceName} is unavailable.", $"{_serviceName} is unreachable.", exception);
        }

        using (response)
        {
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
                       ?? throw new InvalidOperationException($"{_serviceName} returned an empty response.");

            var statusCode = (int)response.StatusCode;
            if (statusCode >= StatusCodes.Status500InternalServerError)
                throw new DownstreamException(StatusCodes.Status503ServiceUnavailable,
                    $"{_serviceName} is unavailable.", $"{_serviceName} responded with status {statusCode}.");

            var problem = await ReadProblemAsync(response, cancellationToken);
            throw new DownstreamException(statusCode, problem?.Title ?? response.ReasonPhrase ?? "Request failed.",
                problem?.Detail);
        }
    }

    private static async Task<ProblemDetails?> ReadProblemAsync(HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<ProblemDetails>(cancellationToken);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
