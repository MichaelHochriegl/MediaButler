using Bunit;
using Frontend.Tests.Component.Shared;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;

namespace Storage.Frontend.Tests.Component;

public abstract class StorageComponentTestContext : ComponentTestContext
{
    protected StorageComponentTestContext()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddStorageApiClient()
            .ConfigureHttpClient(client => client.BaseAddress = BackendAddress);

        Api = new StorageApiStub(Backend);
    }

    private protected StorageApiStub Api { get; }
}
