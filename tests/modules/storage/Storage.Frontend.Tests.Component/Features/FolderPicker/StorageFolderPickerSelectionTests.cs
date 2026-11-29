using AngleSharp.Dom;
using AwesomeAssertions;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Storage.Contracts.Features;
using Storage.Frontend.Features.FolderPicker;

namespace Storage.Frontend.Tests.Component.Features.FolderPicker;

public sealed class StorageFolderPickerSelectionTests : StorageComponentTestContext
{
    private readonly IRenderedComponent<MudDialogProvider> _provider;
    private readonly IRenderedComponent<MudPopoverProvider> _popovers;

    public StorageFolderPickerSelectionTests()
    {
        Api.StubDirectories("test", "", [new("Parent", "Parent")]);
        Api.StubDirectories("test", "Parent", [new("Child", "Parent/Child")]);
        Api.StubDirectories("test", "Parent/Child", []);
        _popovers = Render<MudPopoverProvider>();
        _provider = Render<MudDialogProvider>();
    }

    [Fact]
    public async Task EmptyLocations_DisablesSelectButton()
    {
        // Arrange
        Api.StubLocations([]);

        var dialogs = Services.GetRequiredService<IDialogService>();

        // Act
        await _provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));

        // Assert
        await _provider.WaitForAssertionAsync(() =>
        {
            Api.LocationRequests.Should().Be(1);
            _provider.Markup.Should().Contain("No storage locations available");
            Button("Select this folder").HasAttribute("disabled").Should().BeTrue();
        });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DefaultSelection_SkipsUnavailableLocations(bool hasAvailableLocation)
    {
        // Arrange
        Api.StubLocations([
            new("offline", "Offline storage", false),
            new("test", "Test storage", hasAvailableLocation)
        ]);
        var dialogs = Services.GetRequiredService<IDialogService>();
        var expectedText = hasAvailableLocation ? "Test storage/" : "No storage locations available";
        string[] expectedPaths = hasAvailableLocation ? [""] : [];

        // Act
        await _provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));

        // Assert
        await _provider.WaitForAssertionAsync(() =>
        {
            _provider.FindComponents<MudSelectItem<StorageLocationResponse>>()
                .Should().Contain(item => item.Instance.Value != null && item.Instance.Value.Id == "offline" && item.Instance.Disabled);
            Api.DirectoryRequests("offline").Should().BeEmpty();
            _provider.Markup.Should().Contain(expectedText);
            Button("Select this folder").HasAttribute("disabled").Should().Be(!hasAvailableLocation);
            Api.DirectoryRequests("test").Should().Equal(expectedPaths);
        });
    }

    [Fact]
    public async Task SelectRoot_ReturnsTheStorageLocationWithAnEmptyRelativePath()
    {
        // Arrange
        var dialog = await OpenPickerAsync();

        // Act
        await Button("Select this folder").ClickAsync(new());

        // Assert
        var result = await dialog.Result;
        result.Should().NotBeNull();
        result.Canceled.Should().BeFalse();
        result.Data.Should().Be(new StorageFolderSelection("test", ""));
    }

    [Fact]
    public async Task SelectEmptyFolder_ReturnsTheNestedRelativePath()
    {
        // Arrange
        var dialog = await OpenPickerAsync();
        await OpenFolderAsync("Parent");
        await OpenFolderAsync("Child");
        await _provider.WaitForAssertionAsync(() =>
        {
            _provider.Markup.Should().Contain("No subfolders here");
            _provider.Markup.Should().Contain("Test storage/Parent/Child");
            Button("Select this folder").HasAttribute("disabled").Should().BeFalse();
        });

        // Act
        await Button("Select this folder").ClickAsync(new());

        // Assert
        var result = await dialog.Result;
        result.Should().NotBeNull();
        result.Canceled.Should().BeFalse();
        result.Data.Should().Be(new StorageFolderSelection("test", "Parent/Child"));
    }

    [Fact]
    public async Task Cancel_AfterNavigation_ReturnsNoSelection()
    {
        // Arrange
        var dialog = await OpenPickerAsync();
        await OpenFolderAsync("Parent");

        // Act
        await Button("Cancel").ClickAsync(new());

        // Assert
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
        // Arrange
        var dialog = await OpenPickerAsync();
        await OpenFolderAsync("Parent");
        await OpenFolderAsync("Child");
        await _provider.WaitForAssertionAsync(() => _provider.Markup.Should().Contain("No subfolders here"));

        // Act
        await Button(breadcrumb).ClickAsync(new());

        await _provider.WaitForAssertionAsync(() => Folder(expectedChild).Should().NotBeNull());
        await Button("Select this folder").ClickAsync(new());

        // Assert
        var result = await dialog.Result;
        result.Should().NotBeNull();
        result.Data.Should().Be(new StorageFolderSelection("test", expectedPath));
    }

    [Fact]
    public async Task CurrentFolderBreadcrumb_IsDisabled()
    {
        // Arrange
        await OpenPickerAsync();
        Button("Test storage").HasAttribute("disabled").Should().BeTrue();

        // Act
        await OpenFolderAsync("Parent");

        // Assert
        await _provider.WaitForAssertionAsync(() =>
        {
            Button("Parent").HasAttribute("disabled").Should().BeTrue();
            Button("Test storage").HasAttribute("disabled").Should().BeFalse();
        });
    }

    [Fact]
    public async Task ChangeStorageLocation_ResetsTheSelectionToItsRoot()
    {
        // Arrange
        Api.StubDirectories("video", "", [new("Parent", "Parent")]);
        var dialog = await OpenPickerAsync();
        await OpenFolderAsync("Parent");
        await _provider.WaitForAssertionAsync(() => Folder("Child").Should().NotBeNull());

        // Act
        var locationSelect = _provider.FindComponent<MudSelect<StorageLocationResponse>>();
        await locationSelect.InvokeAsync(locationSelect.Instance.OpenMenu);
        await _popovers.WaitForAssertionAsync(() => _popovers.FindAll("[role='option']")
            .Should().Contain(element => element.TextContent.Trim() == "Video storage"));
        await _popovers.FindAll("[role='option']")
            .Single(element => element.TextContent.Trim() == "Video storage").ClickAsync(new());

        await _provider.WaitForAssertionAsync(() =>
        {
            _provider.Markup.Should().Contain("Video storage/");
            Folder("Parent").Should().NotBeNull();
            Button("Select this folder").HasAttribute("disabled").Should().BeFalse();
        });
        await Button("Select this folder").ClickAsync(new());

        // Assert
        var result = await dialog.Result;
        result.Should().NotBeNull();
        result.Data.Should().Be(new StorageFolderSelection("video", ""));
        Api.DirectoryRequests("video").Should().Contain("");
    }

    private async Task<IDialogReference> OpenPickerAsync()
    {
        Api.StubLocations([new("video", "Video storage", true), new("test", "Test storage", true)]);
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
}
