namespace Gotenberg.Net;

public sealed partial class PdfEndpoints
{
    public Task<GotenbergResponse> MergeAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => PostAsync("merge", form, options, cancellationToken);
}
