namespace Gotenberg.Net;

/// <summary>Gotenberg 9.x PDF operations.</summary>
public sealed partial class PdfEndpoints
{
    private readonly GotenbergClient _client;

    internal PdfEndpoints(GotenbergClient client) => _client = client;

    private Task<GotenbergResponse> PostAsync(
        string operation, GotenbergForm form, GotenbergRequestOptions? options, CancellationToken cancellationToken)
        => _client.PostFormAsync($"forms/pdf/{operation}", form, options, cancellationToken);
}
