namespace Gotenberg.Net;

public sealed partial class SystemEndpoints
{
    /// <summary>Gets Prometheus metrics from Gotenberg 8.x.</summary>
    public Task<GotenbergResponse> GetPrometheusMetricsAsync(
        GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.SendAsync(HttpMethod.Get, "prometheus/metrics", options: options, cancellationToken: cancellationToken);
}
