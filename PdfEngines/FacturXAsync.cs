namespace Gotenberg.Net;

public sealed partial class PdfEnginesEndpoints
{
    public Task<GotenbergResponse> FacturXAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => PostAsync("factur-x", form, options, cancellationToken);
}
