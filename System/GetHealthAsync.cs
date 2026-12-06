namespace Gotenberg.Net;

public sealed partial class SystemEndpoints
{
    public Task<GotenbergResponse> GetHealthAsync(
        GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.SendAsync(HttpMethod.Get, "health", options: options, cancellationToken: cancellationToken);
}
