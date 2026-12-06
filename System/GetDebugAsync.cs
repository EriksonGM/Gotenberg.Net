namespace Gotenberg.Net;

public sealed partial class SystemEndpoints
{
    /// <summary>Gets diagnostics when the instance enables this route.</summary>
    public Task<GotenbergResponse> GetDebugAsync(
        GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.SendAsync(HttpMethod.Get, "debug", options: options, cancellationToken: cancellationToken);
}
