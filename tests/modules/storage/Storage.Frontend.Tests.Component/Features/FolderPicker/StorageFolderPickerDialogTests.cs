using System.Net;
using AngleSharp.Dom;
using AwesomeAssertions;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Services;
using Refit;
using Storage.Contracts.Features;
using Storage.Frontend.Api;
using Storage.Frontend.Features.FolderPicker;

namespace Storage.Frontend.Tests.Component.Features.FolderPicker;

public sealed class StorageFolderPickerDialogTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(3, false)]
    public async Task FolderActivation_NavigatesOncePerClickGesture(long clickDetail, bool shouldNavigate)
    {
        // Arrange
        await using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddMudServices();
        var api = new FakeStorageApi();
        context.Services.AddSingleton<IStorageApi>(api);
        var provider = context.Render<MudDialogProvider>();
        var dialogs = context.Services.GetRequiredService<IDialogService>();
        await provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));
        provider.WaitForAssertion(() => FindFolder(provider, "Parent").Should().NotBeNull());

        await FindFolder(provider, "Parent").ClickAsync(new() { Detail = 1 });
        provider.WaitForAssertion(() => FindFolder(provider, "Child").Should().NotBeNull());
        api.Requests.Should().Equal("", "Parent");

        // Act: the next click can land on the child that replaced the parent row.
        await FindFolder(provider, "Child").ClickAsync(new() { Detail = clickDetail });

        // Assert
        if (shouldNavigate)
        {
            provider.WaitForAssertion(() => api.Requests.Should().Equal("", "Parent", "Parent/Child"));
        }
        else
        {
            api.Requests.Should().Equal("", "Parent");
            FindFolder(provider, "Child").Should().NotBeNull();

            // A later independent click must still work without a cooldown.
            await FindFolder(provider, "Child").ClickAsync(new() { Detail = 1 });
            provider.WaitForAssertion(() => api.Requests.Should().Equal("", "Parent", "Parent/Child"));
        }
    }

    private static IElement FindFolder(IRenderedComponent<MudDialogProvider> provider, string name)
        => provider.FindAll("[role='option']").Single(element => element.TextContent.Trim() == name);

    private sealed class FakeStorageApi : IStorageApi
    {
        public List<string> Requests { get; } = [];

        public Task<IApiResponse<GetStorageLocationsResponse>> GetStorageLocationsAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IApiResponse<GetStorageLocationsResponse>>(
                new ApiResponse<GetStorageLocationsResponse>(
                    new HttpResponseMessage(HttpStatusCode.OK)
                    { RequestMessage = new HttpRequestMessage(HttpMethod.Get, "http://localhost/api/storage/locations") },
                    new GetStorageLocationsResponse([new("test", "Test storage", true)]),
                    new RefitSettings()));

        public async Task<IApiResponse<GetDirectoriesResponse>> GetDirectoriesAsync(
            string locationId, string? relativePath = null, CancellationToken cancellationToken = default)
        {
            Requests.Add(relativePath ?? "");
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();

            return new ApiResponse<GetDirectoriesResponse>(
                new HttpResponseMessage(HttpStatusCode.OK)
                { RequestMessage = new HttpRequestMessage(HttpMethod.Get, $"http://localhost/api/storage/locations/{locationId}/directories") },
                new GetDirectoriesResponse(relativePath switch
                {
                    null or "" => [new("Parent", "Parent")],
                    "Parent" => [new("Child", "Parent/Child")],
                    _ => []
                }),
                new RefitSettings());
        }
    }
}
