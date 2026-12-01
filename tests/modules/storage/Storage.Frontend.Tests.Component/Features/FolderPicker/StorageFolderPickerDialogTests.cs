using System.Globalization;
using AngleSharp.Dom;
using AwesomeAssertions;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Storage.Frontend.Features.FolderPicker;

namespace Storage.Frontend.Tests.Component.Features.FolderPicker;

public sealed class StorageFolderPickerDialogTests : StorageComponentTestContext
{
    private readonly IRenderedComponent<MudDialogProvider> _provider;

    public StorageFolderPickerDialogTests()
    {
        Api.StubLocations([new("test", "Test storage", true)]);
        Api.StubDirectories("test", "", [new("Parent", "Parent")]);
        Api.StubDirectories("test", "Parent", [new("Child", "Parent/Child")]);
        Api.StubDirectories("test", "Parent/Child", []);
        _provider = Render<MudDialogProvider>();
    }

    [Fact]
    public async Task Dialog_GermanCulture_RendersGermanLabels()
    {
        await _provider.InvokeAsync(async () =>
        {
            var previousCulture = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("de-DE");
                var dialogs = Services.GetRequiredService<IDialogService>();
                await dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty);
                await _provider.WaitForAssertionAsync(() =>
                {
                    _provider.Markup.Should().Contain("Diesen Ordner auswählen");
                    _provider.Markup.Should().Contain("Speicherort");
                    FindFolder(_provider, "Parent").Should().NotBeNull();
                });
            }
            finally
            {
                CultureInfo.CurrentUICulture = previousCulture;
            }
        });
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(3, false)]
    public async Task FolderActivation_NavigatesOncePerClickGesture(long clickDetail, bool shouldNavigate)
    {
        // Arrange
        await OpenParentAsync();
        string[] expectedRequests = shouldNavigate ? ["", "Parent", "Parent/Child"] : ["", "Parent"];

        // Act
        await FindFolder(_provider, "Child").ClickAsync(new() { Detail = clickDetail });

        // Assert
        await _provider.WaitForAssertionAsync(() => Api.DirectoryRequests("test").Should().Equal(expectedRequests));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public async Task FolderActivation_AfterRepeatedClick_AllowsIndependentClick(long clickDetail)
    {
        // Arrange
        await OpenParentAsync();
        await FindFolder(_provider, "Child").ClickAsync(new() { Detail = clickDetail });

        // Act
        await FindFolder(_provider, "Child").ClickAsync(new() { Detail = 1 });

        // Assert
        await _provider.WaitForAssertionAsync(() => Api.DirectoryRequests("test").Should().Equal("", "Parent", "Parent/Child"));
    }

    private async Task OpenParentAsync()
    {
        var dialogs = Services.GetRequiredService<IDialogService>();
        await _provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));
        await _provider.WaitForAssertionAsync(() => FindFolder(_provider, "Parent").Should().NotBeNull());
        await FindFolder(_provider, "Parent").ClickAsync(new() { Detail = 1 });
        await _provider.WaitForAssertionAsync(() => FindFolder(_provider, "Child").Should().NotBeNull());
    }

    private static IElement FindFolder(IRenderedComponent<MudDialogProvider> provider, string name)
        => provider.FindAll("[role='option']").Single(element => element.TextContent.Trim() == name);
}
