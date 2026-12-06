namespace Gotenberg.Net;

public sealed partial class PdfEnginesEndpoints
{
    /// <summary>Converts to PDF/A or PDF/UA according to the form fields.</summary>
    public Task<GotenbergResponse> ConvertAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => PostAsync("convert", form, options, cancellationToken);
}
