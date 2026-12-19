using Gateway.Api.Contracts;

namespace Gateway.Api.Clients;

public sealed class PaymentsClient : ServiceClient
{
    public PaymentsClient(HttpClient httpClient) : base(httpClient, "Payments service")
    {
    }

    public Task<AccountResponse> CreateAccountAsync(Guid userId, CancellationToken cancellationToken)
    {
        return SendAsync<AccountResponse>(HttpMethod.Post, "accounts", userId, null, cancellationToken);
    }

    public Task<AccountResponse> TopUpAsync(Guid userId, TopUpRequest request, CancellationToken cancellationToken)
    {
        return SendAsync<AccountResponse>(HttpMethod.Post, "accounts/top-up", userId, request, cancellationToken);
    }

    public Task<AccountResponse> GetBalanceAsync(Guid userId, CancellationToken cancellationToken)
    {
        return SendAsync<AccountResponse>(HttpMethod.Get, "accounts/balance", userId, null, cancellationToken);
    }
}
