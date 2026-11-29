using Bunit;
using WireMock.Server;

namespace Frontend.Tests.Component.Shared;

public abstract class ComponentTestContext : BunitContext
{
    private WireMockServer? _backend = WireMockServer.Start();

    protected WireMockServer Backend => _backend ?? throw new ObjectDisposedException(nameof(ComponentTestContext));

    protected Uri BackendAddress => new(Backend.Urls.Single());

    protected override void Dispose(bool disposing)
    {
        try
        {
            base.Dispose(disposing);
        }
        finally
        {
            // bUnit also calls Dispose(false) after asynchronous disposal.
            if (disposing)
                DisposeBackend();
        }
    }

    protected override async ValueTask DisposeAsyncCore()
    {
        try
        {
            await base.DisposeAsyncCore();
        }
        finally
        {
            DisposeBackend();
        }
    }

    private void DisposeBackend() => Interlocked.Exchange(ref _backend, null)?.Dispose();
}
