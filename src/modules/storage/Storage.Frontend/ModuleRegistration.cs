using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Modules.Common;
using Refit;
using ServiceDiscovery;
using Storage.Frontend.Api;

namespace Storage.Frontend;

/// <summary>
/// Registers library modules in a host application builder.
/// </summary>
public static class ModuleRegistration
{
    /// <summary>
    /// Provides extension methods for registering modules
    /// in a host application builder.
    /// </summary>
    extension(IHostApplicationBuilder builder)
    {
        /// <summary>
        /// Registers the Storage module with the host application builder.
        /// </summary>
        /// <returns>
        /// The same <see cref="IHostApplicationBuilder"/> instance for chaining.
        /// </returns>
        public IHostApplicationBuilder RegisterStorageModule()
        {
            ModuleDescriptors.FrontendAssemblies
                .Add(typeof(ModuleRegistration).Assembly);

            builder.Services.AddStorageApiClient()
                .ConfigureHttpClient(client => { client.BaseAddress = new Uri($"https+http://{Descriptors.Backend}"); });

            return builder;
        }
    }

    public static IHttpClientBuilder AddStorageApiClient(this IServiceCollection services)
    {
        return services.AddRefitGeneratedClient<IStorageApi>(StorageApiJsonContext.Default);
    }
}
