namespace Gotenberg.Net;

public sealed partial class PdfEndpoints
{
    public Task<GotenbergResponse> SplitAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => PostAsync("split", form, options, cancellationToken);
}
