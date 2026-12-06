namespace Gotenberg.Net;

public sealed partial class PdfEnginesEndpoints
{
    public Task<GotenbergResponse> ReadBookmarksAsync(
        GotenbergForm form, GotenbergRequestOptions? options = null, CancellationToken cancellationToken = default)
        => PostAsync("bookmarks/read", form, options, cancellationToken);
}
