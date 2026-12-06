namespace Gotenberg.Net;

/// <summary>Office document conversion.</summary>
public sealed partial class LibreOfficeEndpoints
{
    private readonly GotenbergClient _client;

    internal LibreOfficeEndpoints(GotenbergClient client) => _client = client;
}
