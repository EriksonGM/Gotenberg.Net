using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Gotenberg.Net;

/// <summary>Gotenberg HTTP response. Dispose it after consuming its content.</summary>
public sealed class GotenbergResponse : IDisposable
{
    private readonly string _traceHeaderName;

    internal GotenbergResponse(HttpResponseMessage message, string traceHeaderName)
    {
        Message = message;
        _traceHeaderName = traceHeaderName;
    }

    public HttpResponseMessage Message { get; }
    public HttpStatusCode StatusCode => Message.StatusCode;
    public bool IsSuccessStatusCode => Message.IsSuccessStatusCode;
    public string? MediaType => Message.Content.Headers.ContentType?.MediaType;
    public string? TraceId => GetHeader(_traceHeaderName);
    public string? Version => GetHeader("Gotenberg-Version");

    public string? Filename
    {
        get
        {
            var disposition = Message.Content.Headers.ContentDisposition;
            return disposition?.FileNameStar ?? disposition?.FileName?.Trim('"');
        }
    }

    public string? GetHeader(string name)
        => Message.Headers.TryGetValues(name, out var values) || Message.Content.Headers.TryGetValues(name, out values)
            ? string.Join(", ", values)
            : null;

    public Task<Stream> ReadAsStreamAsync(CancellationToken cancellationToken = default)
        => Message.Content.ReadAsStreamAsync(cancellationToken);

    public Task CopyToAsync(Stream destination, CancellationToken cancellationToken = default)
        => Message.Content.CopyToAsync(destination, cancellationToken);

    public Task<string> ReadAsStringAsync(CancellationToken cancellationToken = default)
        => Message.Content.ReadAsStringAsync(cancellationToken);

    public Task<T?> ReadJsonAsync<T>(JsonSerializerOptions? options = null, CancellationToken cancellationToken = default)
        => Message.Content.ReadFromJsonAsync<T>(options, cancellationToken);

    public async Task EnsureSuccessStatusCodeAsync(CancellationToken cancellationToken = default)
    {
        if (IsSuccessStatusCode)
            return;

        var body = await ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        throw new GotenbergException(StatusCode, Message.ReasonPhrase, body, TraceId);
    }

    public void Dispose() => Message.Dispose();
}
