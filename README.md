# Gotenberg.Net

A .NET client for [Gotenberg](https://gotenberg.dev/). It requires .NET 8 or later and a Gotenberg instance reachable over HTTP or HTTPS. It covers every operation in the [Gotenberg 9.x OpenAPI specification](https://gotenberg.dev/openapi.yaml) and the documented Gotenberg 8.x routes. Each endpoint has its own asynchronous method and source file.

## Install the local package

From the source directory:

```console
dotnet pack -c Release -o artifacts
```

The command creates `artifacts/Gotenberg.Net.1.0.0.nupkg`. Add the `artifacts` directory as a local NuGet source and install `Gotenberg.Net` version `1.0.0` in your application.

## Create a client

Pass the URL of your Gotenberg instance. Include any API root path or reverse proxy prefix in the URL, for example `https://documents.example.com/gotenberg`.

```csharp
using Gotenberg.Net;

var gotenberg = new GotenbergClient("http://localhost:3000");
var form = new GotenbergForm()
    .AddTextFile("index.html", "<h1>Invoice</h1>", "text/html; charset=utf-8")
    .SetField("landscape", true);

using var result = await gotenberg.Chromium.ConvertHtmlAsync(form,
    new GotenbergRequestOptions { OutputFilename = "invoice" });
await result.EnsureSuccessStatusCodeAsync();

await using var output = File.Create("invoice.pdf");
await result.CopyToAsync(output);
```

You can also pass your own `HttpClient` as the second constructor argument, for example to configure a proxy or authentication. Your application owns that `HttpClient`.

## Dependency injection

Register the client at application startup:

```csharp
using Microsoft.Extensions.DependencyInjection;

builder.Services.AddGotenberg(
    builder.Configuration["Gotenberg:BaseUrl"]
        ?? throw new InvalidOperationException("Missing Gotenberg:BaseUrl."))
    .ConfigureHttpClient(http => http.Timeout = TimeSpan.FromMinutes(2));
```

Then inject `GotenbergClient` into a service constructor:

```csharp
using Gotenberg.Net;

public sealed class InvoiceService(GotenbergClient gotenberg)
{
    public Task<GotenbergResponse> ConvertAsync(string path, CancellationToken cancellationToken)
        => gotenberg.LibreOffice.ConvertAsync(
            new GotenbergForm().AddFile(path), cancellationToken: cancellationToken);
}
```

`AddGotenberg` registers a typed client through `IHttpClientFactory` and returns its `IHttpClientBuilder` so you can configure the HTTP transport.

## Forms, stages, and webhooks

- Use `SetField` for strings, numbers, and booleans, and `SetJson` for lists or objects. Use the exact field name from the [route documentation](https://gotenberg.dev/docs/getting-started/routes), for example `SetField("url", "https://example.com")` for `Chromium.ConvertUrlAsync`.
- Use `AddFile` to upload files from disk, memory, or a stream factory, `AddArchive` for ZIP archives, and `SetDownloads` for `downloadFrom`. Use `AddUploadFromPath` or `AddUpload` for named file fields such as `embedded` in 8.x. The client disposes the streams opened by the factory after sending the request.
- Use `SetStages` to chain operations in 9.x. Pass the stages to `Pdf.PipeAsync` or to a conversion endpoint that supports them:

```csharp
var form = new GotenbergForm()
    .AddFile("01.pdf")
    .AddFile("02.pdf")
    .SetStages(
        new PdfStage("merge"),
        new PdfStage("stamp-text", new { text = "DRAFT", x = 72, y = 72 }));

using var result = await gotenberg.Pdf.PipeAsync(form);
await result.EnsureSuccessStatusCodeAsync();
```

Use `GotenbergRequestOptions` to set authentication, a correlation ID, the output filename, and custom headers. To use a [webhook](https://gotenberg.dev/docs/reference/headers#webhook-requests) in 9.x, pass options like these to a conversion. Gotenberg returns HTTP `204` when it accepts the request and sends the result and event to the callback URLs.

```csharp
var options = new GotenbergRequestOptions
{
    TraceId = "invoice-42",
    Webhook = new GotenbergWebhook("https://example.com/result")
    {
        EventsUrl = "https://example.com/events",
        Method = HttpMethod.Put
    }
};
```

## Responses

Dispose each `GotenbergResponse` with `using`. Read files, ZIP archives, and images with `ReadAsStreamAsync` or `CopyToAsync`, JSON with `ReadJsonAsync<T>`, and text with `ReadAsStringAsync`. Access response metadata through `Filename`, `MediaType`, `StatusCode`, `TraceId`, and `GetHeader`. Call `EnsureSuccessStatusCodeAsync` to throw a `GotenbergException` with the HTTP status and error body. You can also inspect both directly, for example when checking instance health.

## Methods by group

| Group | Methods |
| --- | --- |
| `Chromium` | `ConvertUrlAsync`, `ConvertHtmlAsync`, `ConvertMarkdownAsync`, `ScreenshotUrlAsync`, `ScreenshotHtmlAsync`, `ScreenshotMarkdownAsync` |
| `LibreOffice` | `ConvertAsync` |
| `Pdf` · inspection and validation | `GetInfoAsync`, `GetMetadataAsync`, `GetBookmarksAsync`, `GetAttachmentsAsync`, `GetFormAsync`, `ValidateAsync` |
| `Pdf` · pages and pipelines | `PipeAsync`, `MergeAsync`, `SplitAsync`, `SelectAsync`, `DeleteAsync`, `InsertAsync`, `ComposeAsync`, `RotateAsync`, `RenderAsync` |
| `Pdf` · editing | `StampTextAsync`, `StampImageAsync`, `StampPdfAsync`, `SetMetadataAsync`, `ClearMetadataAsync`, `SetBookmarksAsync`, `SetFormAsync`, `FlattenFormAsync`, `FlattenTransparencyAsync`, `ConvertColorsAsync`, `RedactAsync`, `AutotagAsync`, `OptimizeAsync` |
| `Pdf` · attachments and text | `AttachAsync`, `DetachAsync`, `ExtractAttachmentsAsync`, `ExtractTextAsync` |
| `Pdf` · conformance and security | `RemediateAsync`, `EncryptAsync`, `DecryptAsync`, `SignAsync`, `TimestampAsync` |
| `System` | `GetRootAsync`, `GetHealthAsync`, `HeadHealthAsync`, `GetVersionAsync`, `GetDebugAsync`, `GetPrometheusMetricsAsync` (8.x) |
| `PdfEngines` · 8.x | `MergeAsync`, `SplitAsync`, `ConvertAsync`, `ReadMetadataAsync`, `WriteMetadataAsync`, `ReadBookmarksAsync`, `WriteBookmarksAsync`, `EmbedAsync`, `FacturXAsync`, `FlattenAsync`, `OptimizeAsync`, `WatermarkAsync`, `StampAsync`, `RotateAsync`, `EncryptAsync` |

Choose the PDF group and form fields that match your server version. Use `SendAsync` to call additional routes relative to the same instance.
