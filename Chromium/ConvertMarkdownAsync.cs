namespace Gotenberg.Net;

public sealed partial class ChromiumEndpoints
{
    public Task<GotenbergResponse> ConvertMarkdownAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.PostFormAsync("forms/chromium/convert/markdown", form, options, cancellationToken);
}
