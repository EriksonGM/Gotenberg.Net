namespace Gotenberg.Net;

/// <summary>Instance health, diagnostics, and version endpoints.</summary>
public sealed partial class SystemEndpoints
{
    private readonly GotenbergClient _client;

    internal SystemEndpoints(GotenbergClient client) => _client = client;
}
