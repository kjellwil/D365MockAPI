namespace D365.Client;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

public static class D365ClientServiceCollectionExtensions
{
    /// <summary>
    /// Registers ID365JournalClient and its dependencies.
    /// Call builder.Services.Configure&lt;D365ClientOptions&gt;(...) before this, or pass an inline configure action.
    /// </summary>
    public static IServiceCollection AddD365JournalClient(
        this IServiceCollection services,
        Action<D365ClientOptions>? configure = null)
    {
        if (configure is not null)
            services.Configure(configure);

        // Bare HttpClient for auth calls — no base address needed.
        services.AddHttpClient("D365Auth");

        // Named/typed client for the D365 OData API.
        services.AddHttpClient<ID365JournalClient, D365JournalClient>();

        return services;
    }
}
