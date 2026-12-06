using System.Text;

namespace Gotenberg.Net;

/// <summary>HTTP client for a Gotenberg instance.</summary>
public sealed class GotenbergClient
{
    private static readonly HttpClient SharedHttpClient = new(CreateHandler());
    private readonly HttpClient _httpClient;

    public GotenbergClient(string instanceAddress, HttpClient? httpClient = null)
        : this(new Uri(instanceAddress, UriKind.Absolute), httpClient)
    {
    }

    public GotenbergClient(Uri instanceAddress, HttpClient? httpClient = null)
    {
        BaseAddress = NormalizeAddress(instanceAddress);
        _httpClient = httpClient ?? SharedHttpClient;
        Chromium = new(this);
        LibreOffice = new(this);
        Pdf = new(this);
        PdfEngines = new(this);
        System = new(this);
    }

    public Uri BaseAddress { get; }
    public ChromiumEndpoints Chromium { get; }
    public LibreOfficeEndpoints LibreOffice { get; }
    public PdfEndpoints Pdf { get; }
    public PdfEnginesEndpoints PdfEngines { get; }
    public SystemEndpoints System { get; }

    /// <summary>Sends a request to a route relative to the instance URL.</summary>
    public async Task<GotenbergResponse> SendAsync(
        HttpMethod method,
        string route,
        GotenbergForm? form = null,
        GotenbergRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(route);
        cancellationToken.ThrowIfCancellationRequested();

        if (!Uri.TryCreate(route.TrimStart('/'), UriKind.Relative, out var relativeRoute))
            throw new ArgumentException("The route must be relative to the instance URL.", nameof(route));

        var destination = new Uri(BaseAddress, relativeRoute);
        if (destination.Scheme != BaseAddress.Scheme ||
            destination.Authority != BaseAddress.Authority ||
            destination.UserInfo.Length != 0 ||
            !destination.AbsolutePath.StartsWith(BaseAddress.AbsolutePath, StringComparison.Ordinal) ||
            destination.Fragment.Length != 0)
        {
            throw new ArgumentException("The route must stay within the instance URL.", nameof(route));
        }

        using var request = new HttpRequestMessage(method, destination);
        options?.ApplyTo(request.Headers);
        request.Content = form?.CreateContent();
        var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        return new GotenbergResponse(response, options?.TraceHeaderName ?? GotenbergRequestOptions.DefaultTraceHeaderName);
    }

    internal Task<GotenbergResponse> PostFormAsync(
        string route, GotenbergForm form, GotenbergRequestOptions? options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return SendAsync(HttpMethod.Post, route, form, options, cancellationToken);
    }

    internal static Uri NormalizeAddress(Uri address)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (!address.IsAbsoluteUri ||
            (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps) ||
            address.Query.Length != 0 || address.Fragment.Length != 0 || address.UserInfo.Length != 0)
        {
            throw new ArgumentException("Enter an absolute HTTP(S) URL without credentials, a query, or a fragment.", nameof(address));
        }

        return address.AbsolutePath.EndsWith('/') ? address : new Uri(address.AbsoluteUri + "/");
    }

    internal static SocketsHttpHandler CreateHandler() => new()
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
        UseCookies = false,
        AllowAutoRedirect = false,
        RequestHeaderEncodingSelector = static (name, _) =>
            name.Equals(GotenbergRequestOptions.OutputFilenameHeaderName, StringComparison.OrdinalIgnoreCase) ? Encoding.UTF8 : null
    };
}
