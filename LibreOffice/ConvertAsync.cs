namespace Gotenberg.Net;

public sealed partial class LibreOfficeEndpoints
{
    public Task<GotenbergResponse> ConvertAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _client.PostFormAsync("forms/libreoffice/convert", form, options, cancellationToken);
}
