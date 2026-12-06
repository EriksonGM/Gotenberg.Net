using System.Net.Http.Headers;
using System.Text.Json;

namespace Gotenberg.Net;

public sealed class GotenbergRequestOptions
{
    internal const string DefaultTraceHeaderName = "Gotenberg-Trace";
    internal const string OutputFilenameHeaderName = "Gotenberg-Output-Filename";

    /// <summary>Output filename without an extension.</summary>
    public string? OutputFilename { get; init; }
    public string? TraceId { get; init; }
    public string TraceHeaderName { get; init; } = DefaultTraceHeaderName;
    public AuthenticationHeaderValue? Authorization { get; init; }
    public GotenbergWebhook? Webhook { get; init; }

    /// <summary>Additional HTTP headers, such as traceparent and baggage.</summary>
    public IReadOnlyDictionary<string, string>? Headers { get; init; }

    internal void ApplyTo(HttpRequestHeaders headers)
    {
        if (Headers is not null)
        {
            foreach (var (name, value) in Headers)
                headers.Add(name, value);
        }

        SetHeader(headers, OutputFilenameHeaderName, OutputFilename);
        SetHeader(headers, TraceHeaderName, TraceId);
        if (Authorization is not null)
            headers.Authorization = Authorization;

        if (Webhook is not { } webhook)
            return;

        SetHeader(headers, "Gotenberg-Webhook-Url", webhook.Url);
        SetHeader(headers, "Gotenberg-Webhook-Events-Url", webhook.EventsUrl);
        SetHeader(headers, "Gotenberg-Webhook-Method", webhook.Method?.Method);
        SetHeader(headers, "Gotenberg-Webhook-Error-Url", webhook.ErrorUrl);
        SetHeader(headers, "Gotenberg-Webhook-Error-Method", webhook.ErrorMethod?.Method);
        if (webhook.ExtraHttpHeaders is not null)
            SetHeader(headers, "Gotenberg-Webhook-Extra-Http-Headers", JsonSerializer.Serialize(webhook.ExtraHttpHeaders));
    }

    private static void SetHeader(HttpRequestHeaders headers, string name, string? value)
    {
        if (value is null)
            return;

        headers.Remove(name);
        headers.Add(name, value);
    }
}
