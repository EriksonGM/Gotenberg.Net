namespace Gotenberg.Net;

public sealed partial class PdfEndpoints
{
    public Task<GotenbergResponse> RenderAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => PostAsync("render", form, options, cancellationToken);
}
