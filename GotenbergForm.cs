using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Gotenberg.Net;

/// <summary>Multipart form for a Gotenberg conversion or operation.</summary>
public sealed class GotenbergForm
{
    private static readonly JsonSerializerOptions FormJsonOptions = new(JsonSerializerDefaults.Web);
    private readonly Dictionary<string, string> _fields = new(StringComparer.Ordinal);
    private readonly List<Upload> _uploads = [];

    /// <summary>Sets a field using its exact API name.</summary>
    public GotenbergForm SetField(string name, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(value);
        _fields[name] = value;
        return this;
    }

    public GotenbergForm SetField(string name, bool value)
        => SetField(name, value ? "true" : "false");

    public GotenbergForm SetField(string name, IFormattable value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return SetField(name, value.ToString(null, CultureInfo.InvariantCulture));
    }

    /// <summary>Serializes a value as JSON into a multipart field.</summary>
    public GotenbergForm SetJson<T>(string name, T value, JsonSerializerOptions? options = null)
        => SetField(name, JsonSerializer.Serialize(value, options ?? FormJsonOptions));

    public GotenbergForm SetDownloads(params GotenbergDownload[] downloads)
        => SetJson("downloadFrom", downloads);

    public GotenbergForm SetStages(params PdfStage[] stages)
    {
        ArgumentNullException.ThrowIfNull(stages);
        return SetJson("stages", stages.Select(stage => stage.ToJson(FormJsonOptions)).ToArray());
    }

    public GotenbergForm AddFile(string path, string? fileName = null, string? contentType = null)
        => AddUploadFromPath("files", path, fileName, contentType);

    public GotenbergForm AddFile(string fileName, byte[] data, string? contentType = null)
    {
        ArgumentNullException.ThrowIfNull(data);
        return AddUpload("files", fileName, () => new MemoryStream(data, writable: false), contentType);
    }

    public GotenbergForm AddFile(string fileName, Func<Stream> openStream, string? contentType = null)
        => AddUpload("files", fileName, openStream, contentType);

    public GotenbergForm AddTextFile(string fileName, string text, string? contentType = null)
        => AddFile(fileName, Encoding.UTF8.GetBytes(text), contentType ?? "text/plain; charset=utf-8");

    public GotenbergForm AddArchive(string path, string? fileName = null)
        => AddUploadFromPath("archives", path, fileName, "application/zip");

    public GotenbergForm AddArchive(string fileName, Func<Stream> openStream)
        => AddUpload("archives", fileName, openStream, "application/zip");

    /// <summary>Uploads a file from disk under a field such as <c>embedded</c>, <c>stamp</c>, or <c>watermark</c>.</summary>
    public GotenbergForm AddUploadFromPath(string fieldName, string path, string? fileName = null, string? contentType = null)
    {
        var fullPath = Path.GetFullPath(path);
        return AddUpload(fieldName, fileName ?? Path.GetFileName(fullPath), () => File.OpenRead(fullPath), contentType);
    }

    /// <summary>Uploads a file. The factory must open a new stream for each send; the client disposes it.</summary>
    public GotenbergForm AddUpload(string fieldName, string fileName, Func<Stream> openStream, string? contentType = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fieldName);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentNullException.ThrowIfNull(openStream);
        var mediaType = MediaTypeHeaderValue.Parse(contentType ?? "application/octet-stream");
        _uploads.Add(new Upload(fieldName, fileName, openStream, mediaType));
        return this;
    }

    internal MultipartFormDataContent CreateContent()
    {
        var content = new MultipartFormDataContent();
        try
        {
            foreach (var (name, value) in _fields)
                content.Add(new StringContent(value, Encoding.UTF8), name);

            foreach (var upload in _uploads)
            {
                var part = new StreamContent(upload.OpenStream());
                try
                {
                    part.Headers.ContentType = upload.ContentType;
                    content.Add(part, upload.FieldName, upload.FileName);
                }
                catch
                {
                    part.Dispose();
                    throw;
                }
            }

            return content;
        }
        catch
        {
            content.Dispose();
            throw;
        }
    }

    private sealed record Upload(string FieldName, string FileName, Func<Stream> OpenStream, MediaTypeHeaderValue ContentType);
}
