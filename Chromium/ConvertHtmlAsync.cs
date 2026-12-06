namespace Gotenberg.Net;

public sealed partial class ChromiumEndpoints
{
    public Task<GotenbergResponse> ConvertHtmlAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.PostFormAsync("forms/chromium/convert/html", form, options, cancellationToken);
}
