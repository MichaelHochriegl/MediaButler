using Bunit;
using Frontend.Tests.Component.Shared;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;
using Refit;
using Storage.Frontend.Api;

namespace Storage.Frontend.Tests.Component;

public abstract class StorageComponentTestContext : ComponentTestContext
{
    protected StorageComponentTestContext()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddLocalization();
        Services.AddRefitGeneratedClient<IStorageApi>()
            .ConfigureHttpClient(client => client.BaseAddress = BackendAddress);

        Api = new StorageApiStub(Backend);
    }

    private protected StorageApiStub Api { get; }
}
