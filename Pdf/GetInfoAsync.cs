namespace Gotenberg.Net;

public sealed partial class PdfEndpoints
{
    public Task<GotenbergResponse> GetInfoAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => PostAsync("info", form, options, cancellationToken);
}
