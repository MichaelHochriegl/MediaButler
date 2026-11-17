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

public sealed class StorageFolderPickerSelectionTests : BunitContext
{
    private readonly FakeStorageApi _api = new();
    private readonly IRenderedComponent<MudDialogProvider> _provider;
    private readonly IRenderedComponent<MudPopoverProvider> _popovers;

    public StorageFolderPickerSelectionTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddSingleton<IStorageApi>(_api);
        _popovers = Render<MudPopoverProvider>();
        _provider = Render<MudDialogProvider>();
    }

    [Fact]
    public async Task SelectRoot_ReturnsTheStorageLocationWithAnEmptyRelativePath()
    {
        var dialog = await OpenPickerAsync();

        await Button("Select this folder").ClickAsync(new());

        var result = await dialog.Result;
        result.Should().NotBeNull();
        result.Canceled.Should().BeFalse();
        result.Data.Should().Be(new StorageFolderSelection("test", ""));
    }

    [Fact]
    public async Task SelectEmptyFolder_ReturnsTheNestedRelativePath()
    {
        var dialog = await OpenPickerAsync();
        await OpenFolderAsync("Parent");
        await OpenFolderAsync("Child");
        await _provider.WaitForAssertionAsync(() =>
        {
            _provider.Markup.Should().Contain("No subfolders here");
            _provider.Markup.Should().Contain("Test storage/Parent/Child");
            Button("Select this folder").HasAttribute("disabled").Should().BeFalse();
        });

        await Button("Select this folder").ClickAsync(new());

        var result = await dialog.Result;
        result.Should().NotBeNull();
        result.Canceled.Should().BeFalse();
        result.Data.Should().Be(new StorageFolderSelection("test", "Parent/Child"));
    }

    [Fact]
    public async Task Cancel_AfterNavigation_ReturnsNoSelection()
    {
        var dialog = await OpenPickerAsync();
        await OpenFolderAsync("Parent");

        await Button("Cancel").ClickAsync(new());

        var result = await dialog.Result;
        result.Should().NotBeNull();
        result.Canceled.Should().BeTrue();
        result.Data.Should().BeNull();
    }

    [Theory]
    [InlineData("Parent", "Parent", "Child")]
    [InlineData("Test storage", "", "Parent")]
    public async Task Breadcrumb_OpensTheAncestorFolder(
        string breadcrumb, string expectedPath, string expectedChild)
    {
        var dialog = await OpenPickerAsync();
        await OpenFolderAsync("Parent");
        await OpenFolderAsync("Child");
        await _provider.WaitForAssertionAsync(() => _provider.Markup.Should().Contain("No subfolders here"));

        await Button(breadcrumb).ClickAsync(new());

        await _provider.WaitForAssertionAsync(() => Folder(expectedChild).Should().NotBeNull());
        await Button("Select this folder").ClickAsync(new());
        var result = await dialog.Result;
        result.Should().NotBeNull();
        result.Data.Should().Be(new StorageFolderSelection("test", expectedPath));
    }

    [Fact]
    public async Task CurrentFolderBreadcrumb_IsDisabled()
    {
        await OpenPickerAsync();
        Button("Test storage").HasAttribute("disabled").Should().BeTrue();
        await OpenFolderAsync("Parent");

        await _provider.WaitForAssertionAsync(() =>
        {
            Button("Parent").HasAttribute("disabled").Should().BeTrue();
            Button("Test storage").HasAttribute("disabled").Should().BeFalse();
        });
    }

    [Fact]
    public async Task ChangeStorageLocation_ResetsTheSelectionToItsRoot()
    {
        var dialog = await OpenPickerAsync();
        await OpenFolderAsync("Parent");
        await _provider.WaitForAssertionAsync(() => Folder("Child").Should().NotBeNull());

        var locationSelect = _provider.FindComponent<MudSelect<StorageLocationResponse>>();
        await locationSelect.InvokeAsync(locationSelect.Instance.OpenMenu);
        await _popovers.WaitForAssertionAsync(() => _popovers.FindAll("[role='option']")
            .Should().Contain(element => element.TextContent.Trim() == "Video storage"));
        await _popovers.FindAll("[role='option']")
            .Single(element => element.TextContent.Trim() == "Video storage").ClickAsync(new());

        await _provider.WaitForAssertionAsync(() =>
        {
            _api.Requests.Should().Contain(("video", ""));
            _provider.Markup.Should().Contain("Video storage/");
            Folder("Parent").Should().NotBeNull();
        });
        await Button("Select this folder").ClickAsync(new());
        var result = await dialog.Result;
        result.Should().NotBeNull();
        result.Data.Should().Be(new StorageFolderSelection("video", ""));
    }

    private async Task<IDialogReference> OpenPickerAsync()
    {
        var dialogs = Services.GetRequiredService<IDialogService>();
        var dialog = await _provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));
        await _provider.WaitForAssertionAsync(() => Folder("Parent").Should().NotBeNull());
        return dialog;
    }

    private async Task OpenFolderAsync(string name)
    {
        await _provider.WaitForAssertionAsync(() => Folder(name).Should().NotBeNull());
        await Folder(name).ClickAsync(new() { Detail = 1 });
    }

    private IElement Folder(string name) => _provider.FindAll("[role='option']")
        .Single(element => element.TextContent.Trim() == name);

    private IElement Button(string text) => _provider.FindAll("button")
        .Single(element => element.TextContent.Trim() == text);

    private sealed class FakeStorageApi : IStorageApi
    {
        public List<(string LocationId, string RelativePath)> Requests { get; } = [];

        public Task<IApiResponse<GetStorageLocationsResponse>> GetStorageLocationsAsync(
            CancellationToken cancellationToken = default) => Task.FromResult(Success(
            new GetStorageLocationsResponse([
                new("video", "Video storage", true),
                new("test", "Test storage", true)
            ])));

        public async Task<IApiResponse<GetDirectoriesResponse>> GetDirectoriesAsync(
            string locationId, string? relativePath = null, CancellationToken cancellationToken = default)
        {
            Requests.Add((locationId, relativePath ?? ""));
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();

            return Success(new GetDirectoriesResponse(relativePath switch
            {
                null or "" => [new("Parent", "Parent")],
                "Parent" => [new("Child", "Parent/Child")],
                _ => []
            }));
        }

        private static IApiResponse<T> Success<T>(T content) => new ApiResponse<T>(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                RequestMessage = new HttpRequestMessage(HttpMethod.Get, "http://localhost/api/storage")
            }, content, new RefitSettings());
    }
}
