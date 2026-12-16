using Gateway.Api.Contracts;

namespace Gateway.Api.Clients;

public sealed class OrdersClient : ServiceClient
{
    public OrdersClient(HttpClient httpClient) : base(httpClient, "Orders service")
    {
    }

    public Task<OrderResponse> CreateAsync(Guid userId, CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        return SendAsync<OrderResponse>(HttpMethod.Post, "orders", userId, request, cancellationToken);
    }

    public Task<IReadOnlyList<OrderResponse>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        return SendAsync<IReadOnlyList<OrderResponse>>(HttpMethod.Get, "orders", userId, null, cancellationToken);
    }

    public Task<OrderResponse> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken)
    {
        return SendAsync<OrderResponse>(HttpMethod.Get, $"orders/{id}", userId, null, cancellationToken);
    }
}
