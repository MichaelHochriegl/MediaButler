using System.Net;
using AwesomeAssertions;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Storage.Frontend.Features.FolderPicker;
using TestContext = Xunit.TestContext;

namespace Storage.Frontend.Tests.Component.Features.FolderPicker;

public sealed class StorageFolderPickerRetryTests : StorageComponentTestContext
{
    [Fact]
    public async Task Retry_WhenAllLocationsWereUnavailable_BrowsesTheRecoveredLocation()
    {
        // Arrange
        Api.StubLocations([new("test", "Test storage", false)]);
        var provider = Render<MudDialogProvider>();
        var dialogs = Services.GetRequiredService<IDialogService>();
        await provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));
        await provider.WaitForAssertionAsync(() => provider.Markup.Should().Contain("No storage locations available"));
        provider.Find("#btn-confirm").HasAttribute("disabled").Should().BeTrue();
        Api.DirectoryRequests("test").Should().BeEmpty();

        Backend.ResetMappings();
        Api.StubLocations([new("test", "Test storage", true)]);
        Api.StubDirectories("test", "", [new("Parent", "Parent")]);

        // Act
        await provider.FindAll("button").Single(element => element.TextContent.Trim() == "Retry")
            .ClickAsync(new());

        // Assert
        await provider.WaitForAssertionAsync(() =>
        {
            Api.LocationRequests.Should().Be(2);
            Api.DirectoryRequests("test").Should().Equal("");
            provider.FindAll("[role='option']").Should()
                .ContainSingle(element => element.TextContent.Trim() == "Parent");
            provider.Find("#btn-confirm").HasAttribute("disabled").Should().BeFalse();
        });
    }

    [Fact]
    public async Task Retry_AfterStorageLocationsBecomeAvailable_LoadsLocationsAndTheirRootFolder()
    {
        // Arrange
        Api.StubLocations([new("test", "Test storage", true)]);
        Api.StubDirectories("test", "", [new("Parent", "Parent")]);
        var failureMapping = Api.FailLocations(HttpStatusCode.ServiceUnavailable);
        var provider = Render<MudDialogProvider>();
        var dialogs = Services.GetRequiredService<IDialogService>();
        var dialog = await provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));
        await provider.WaitForAssertionAsync(() => provider.Markup.Should().Contain("Couldn't load storage locations"));
        provider.Find("#btn-confirm").HasAttribute("disabled").Should().BeTrue();
        Api.DirectoryRequests("test").Should().BeEmpty();

        Api.RemoveFailure(failureMapping);

        // Act
        await provider.FindAll("button").Single(element => element.TextContent.Trim() == "Retry")
            .ClickAsync(new());

        await provider.WaitForAssertionAsync(() =>
        {
            provider.Markup.Should().NotContain("Couldn't load storage locations");
            provider.FindAll("[role='option']").Should()
                .ContainSingle(element => element.TextContent.Trim() == "Parent");
        });
        await provider.Find("#btn-confirm").ClickAsync(new());
        var result = await dialog.Result.WaitAsync(TestContext.Current.CancellationToken);

        // Assert
        Api.LocationRequests.Should().Be(2);
        Api.DirectoryRequests("test").Should().Equal("");
        result.Should().NotBeNull();
        result.Canceled.Should().BeFalse();
        result.Data.Should().Be(new StorageFolderSelection("test", ""));
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden, "Parent")]
    [InlineData(HttpStatusCode.NotFound, "Parent")]
    [InlineData(HttpStatusCode.ServiceUnavailable, "Parent")]
    [InlineData(HttpStatusCode.ServiceUnavailable, "")]
    public async Task Confirm_AfterFolderRetry_SelectsTheOriginallyRequestedFolder(HttpStatusCode failure, string failedPath)
    {
        // Arrange
        Api.StubLocations([new("test", "Test storage", true)]);
        Api.StubDirectories("test", "", [new("Parent", "Parent")]);
        Api.StubDirectories("test", "Parent", [new("Child", "Parent/Child")]);
        var failureMapping = Api.FailDirectories("test", failedPath, failure);
        var provider = Render<MudDialogProvider>();
        var dialogs = Services.GetRequiredService<IDialogService>();
        var dialog = await provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));
        var expectedFolder = failedPath == "" ? "Parent" : "Child";
        string[] expectedRequests = failedPath == "" ? ["", ""] : ["", "Parent", "Parent"];
        if (failedPath != "")
        {
            await provider.WaitForAssertionAsync(() => provider.FindAll("[role='option']")
                .Should().ContainSingle(element => element.TextContent.Trim() == "Parent"));
            await provider.FindAll("[role='option']").Single(element => element.TextContent.Trim() == "Parent")
                .ClickAsync(new() { Detail = 1 });
        }
        await provider.WaitForAssertionAsync(() => provider.Markup.Should().Contain("Couldn't open this folder"));
        provider.Find("#btn-confirm").HasAttribute("disabled").Should().BeTrue();

        Api.RemoveFailure(failureMapping);

        // Act
        await provider.FindAll("button").Single(element => element.TextContent.Trim() == "Retry")
            .ClickAsync(new());

        await provider.WaitForAssertionAsync(() =>
        {
            Api.DirectoryRequests("test").Should().Equal(expectedRequests);
            provider.Markup.Should().NotContain("Couldn't open this folder");
            provider.FindAll("[role='option']").Should()
                .ContainSingle(element => element.TextContent.Trim() == expectedFolder);
            provider.Find("#btn-confirm").HasAttribute("disabled").Should().BeFalse();
        });

        await provider.Find("#btn-confirm").ClickAsync(new());
        var result = await dialog.Result.WaitAsync(TestContext.Current.CancellationToken);

        // Assert
        Api.LocationRequests.Should().Be(1);
        result.Should().NotBeNull();
        result.Canceled.Should().BeFalse();
        result.Data.Should().Be(new StorageFolderSelection("test", failedPath));
    }
}
