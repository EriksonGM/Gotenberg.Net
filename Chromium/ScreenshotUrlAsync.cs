namespace Gotenberg.Net;

public sealed partial class ChromiumEndpoints
{
    public Task<GotenbergResponse> ScreenshotUrlAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.PostFormAsync("forms/chromium/screenshot/url", form, options, cancellationToken);
}
