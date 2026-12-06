namespace Gotenberg.Net;

public sealed partial class SystemEndpoints
{
    public Task<GotenbergResponse> GetVersionAsync(
        GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.SendAsync(HttpMethod.Get, "version", options: options, cancellationToken: cancellationToken);
}
