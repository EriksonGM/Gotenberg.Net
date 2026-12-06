namespace Gotenberg.Net;

/// <summary>Gotenberg 8.x PDF operations.</summary>
public sealed partial class PdfEnginesEndpoints
{
    private readonly GotenbergClient _client;

    internal PdfEnginesEndpoints(GotenbergClient client) => _client = client;

    private Task<GotenbergResponse> PostAsync(
        string operation, GotenbergForm form, GotenbergRequestOptions? options, CancellationToken cancellationToken)
        => _client.PostFormAsync($"forms/pdfengines/{operation}", form, options, cancellationToken);
}
