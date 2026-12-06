using System.Net;

namespace Gotenberg.Net;

public sealed class GotenbergException : HttpRequestException
{
    internal GotenbergException(HttpStatusCode statusCode, string? reasonPhrase, string responseBody, string? traceId)
        : base($"Gotenberg HTTP {(int)statusCode}: {(string.IsNullOrWhiteSpace(responseBody) ? reasonPhrase : responseBody)}",
            inner: null, statusCode)
    {
        ResponseBody = responseBody;
        TraceId = traceId;
    }

    public string ResponseBody { get; }
    public string? TraceId { get; }
}
