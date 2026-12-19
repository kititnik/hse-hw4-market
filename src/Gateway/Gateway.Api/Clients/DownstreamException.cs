namespace Gateway.Api.Clients;

public sealed class DownstreamException : Exception
{
    public int StatusCode { get; }
    public string Title { get; }
    public string? Detail { get; }

    public DownstreamException(int statusCode, string title, string? detail, Exception? innerException = null)
        : base(title, innerException)
    {
        StatusCode = statusCode;
        Title = title;
        Detail = detail;
    }
}
