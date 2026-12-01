using System.Net;
using AwesomeAssertions;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Services;
using Refit;
using Storage.Contracts.Features;
using Storage.Frontend.Api;
using Storage.Frontend.Features.FolderPicker;
using TestContext = Xunit.TestContext;

namespace Storage.Frontend.Tests.Component.Features.FolderPicker;

public sealed class StorageFolderPickerCancellationTests : BunitContext
{
    private const string LocationsPath = "/api/storage/locations";
    private const string DirectoriesPath = "/api/storage/locations/test/directories";
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(5);

    [Theory]
    [InlineData(LocationsPath)]
    [InlineData(DirectoriesPath)]
    public async Task Cancel_CancelsThePendingStorageRequest(string pendingPath)
    {
        // Arrange
        using var handler = new PendingStorageRequest(pendingPath);
        var (provider, dialog) = await OpenPickerAsync(handler);
        var cancellationToken = TestContext.Current.CancellationToken;
        await handler.Started.WaitAsync(RequestTimeout, cancellationToken);

        // Act
        await provider.FindAll("button").Single(element => element.TextContent.Trim() == "Cancel")
            .ClickAsync(new());

        // Assert
        await handler.Canceled.WaitAsync(RequestTimeout, cancellationToken);
        var result = await dialog.Result.WaitAsync(RequestTimeout, cancellationToken);
        result.Should().NotBeNull();
        result.Canceled.Should().BeTrue();
    }

    [Fact]
    public async Task ClosingTheDialog_CancelsThePendingDirectoryRequest()
    {
        // Arrange
        using var handler = new PendingStorageRequest(DirectoriesPath);
        var (provider, dialog) = await OpenPickerAsync(handler);
        var cancellationToken = TestContext.Current.CancellationToken;
        await handler.Started.WaitAsync(RequestTimeout, cancellationToken);

        // Act
        await provider.InvokeAsync(() => dialog.Close(DialogResult.Cancel()));

        // Assert
        await handler.Canceled.WaitAsync(RequestTimeout, cancellationToken);
    }

    private async Task<(IRenderedComponent<MudDialogProvider> Provider, IDialogReference Dialog)> OpenPickerAsync(
        PendingStorageRequest handler)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddLocalization();
        Services.AddRefitGeneratedClient<IStorageApi>()
            .ConfigureHttpClient(client => client.BaseAddress = new Uri("http://storage.test"))
            .ConfigurePrimaryHttpMessageHandler(() => handler);

        var provider = Render<MudDialogProvider>();
        var dialogs = Services.GetRequiredService<IDialogService>();
        var dialog = await provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));
        return (provider, dialog);
    }

    private sealed class PendingStorageRequest(string pendingPath) : HttpMessageHandler
    {
        private readonly TaskCompletionSource _started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource _canceled = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Started => _started.Task;
        public Task Canceled => _canceled.Task;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri?.AbsolutePath;
            if (path == pendingPath)
            {
                _started.SetResult();
                try
                {
                    await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    _canceled.SetResult();
                    throw;
                }
            }

            if (path == LocationsPath)
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(new GetStorageLocationsResponse([new("test", "Test storage", true)]))
                };
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }
}
