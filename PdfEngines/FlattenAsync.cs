namespace Gotenberg.Net;

public sealed partial class PdfEnginesEndpoints
{
    public Task<GotenbergResponse> FlattenAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => PostAsync("flatten", form, options, cancellationToken);
}
