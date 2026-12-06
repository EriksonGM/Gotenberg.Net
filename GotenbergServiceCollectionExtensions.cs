using Gotenberg.Net;

namespace Microsoft.Extensions.DependencyInjection;

public static class GotenbergServiceCollectionExtensions
{
    public static IHttpClientBuilder AddGotenberg(this IServiceCollection services, string instanceAddress)
        => services.AddGotenberg(new Uri(instanceAddress, UriKind.Absolute));

    public static IHttpClientBuilder AddGotenberg(this IServiceCollection services, Uri instanceAddress)
    {
        ArgumentNullException.ThrowIfNull(services);
        var baseAddress = GotenbergClient.NormalizeAddress(instanceAddress);

        return services.AddHttpClient("Gotenberg.Net.GotenbergClient", client => client.BaseAddress = baseAddress)
            .ConfigurePrimaryHttpMessageHandler(GotenbergClient.CreateHandler)
            .RedactLoggedHeaders(static _ => true)
            .AddTypedClient(static (httpClient, _) => new GotenbergClient(httpClient.BaseAddress!, httpClient));
    }
}
