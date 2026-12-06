namespace Gotenberg.Net;

public sealed partial class PdfEndpoints
{
    public Task<GotenbergResponse> StampImageAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => PostAsync("stamp-image", form, options, cancellationToken);
}
