namespace Gotenberg.Net;

public sealed partial class ChromiumEndpoints
{
    public Task<GotenbergResponse> ConvertUrlAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.PostFormAsync("forms/chromium/convert/url", form, options, cancellationToken);
}
