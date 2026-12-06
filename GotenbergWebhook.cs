namespace Gotenberg.Net;

public sealed record GotenbergWebhook(string Url)
{
    /// <summary>Event callback URL. Required by Gotenberg 9.x.</summary>
    public string? EventsUrl { get; init; }
    public HttpMethod? Method { get; init; }
    public IReadOnlyDictionary<string, string>? ExtraHttpHeaders { get; init; }

    /// <summary>Error callback URL for Gotenberg 8.x servers that support it.</summary>
    public string? ErrorUrl { get; init; }
    public HttpMethod? ErrorMethod { get; init; }
}
