namespace Gotenberg.Net;

public sealed partial class SystemEndpoints
{
    public Task<GotenbergResponse> HeadHealthAsync(
        GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.SendAsync(HttpMethod.Head, "health", options: options, cancellationToken: cancellationToken);
}
