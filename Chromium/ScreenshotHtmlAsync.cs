namespace Gotenberg.Net;

public sealed partial class ChromiumEndpoints
{
    public Task<GotenbergResponse> ScreenshotHtmlAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.PostFormAsync("forms/chromium/screenshot/html", form, options, cancellationToken);
}
