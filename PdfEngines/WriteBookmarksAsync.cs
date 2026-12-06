namespace Gotenberg.Net;

public sealed partial class PdfEnginesEndpoints
{
    public Task<GotenbergResponse> WriteBookmarksAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => PostAsync("bookmarks/write", form, options, cancellationToken);
}
