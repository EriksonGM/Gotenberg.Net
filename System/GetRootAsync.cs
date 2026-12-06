namespace Gotenberg.Net;

public sealed partial class SystemEndpoints
{
    public Task<GotenbergResponse> GetRootAsync(
        GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.SendAsync(HttpMethod.Get, "/", options: options, cancellationToken: cancellationToken);
}
