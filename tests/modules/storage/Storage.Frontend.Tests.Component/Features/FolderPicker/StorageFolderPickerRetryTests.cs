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

namespace Storage.Frontend.Tests.Component.Features.FolderPicker;

public sealed class StorageFolderPickerRetryTests
{
    [Fact]
    public async Task Retry_AfterStorageLocationsBecomeAvailable_LoadsLocationsAndTheirRootFolder()
    {
        await using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddMudServices();
        var api = new RecoveringStorageApi
        {
            LocationFailure = HttpStatusCode.ServiceUnavailable,
            FailurePath = ""
        };
        context.Services.AddSingleton<IStorageApi>(api);
        var provider = context.Render<MudDialogProvider>();
        var dialogs = context.Services.GetRequiredService<IDialogService>();
        var dialog = await provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));
        await provider.WaitForAssertionAsync(() => provider.Markup.Should().Contain("Couldn't open this folder"));
        api.Requests.Should().BeEmpty();

        api.LocationFailure = null;
        await provider.FindAll("button").Single(element => element.TextContent.Trim() == "Retry")
            .ClickAsync(new());

        await provider.WaitForAssertionAsync(() =>
        {
            api.LocationRequests.Should().Be(2);
            api.Requests.Should().Equal("");
            provider.Markup.Should().NotContain("Couldn't open this folder");
            provider.FindAll("[role='option']").Should()
                .ContainSingle(element => element.TextContent.Trim() == "Parent");
        });
        await provider.FindAll("button").Single(element => element.TextContent.Trim() == "Select this folder")
            .ClickAsync(new());
        var result = await dialog.Result;
        result.Should().NotBeNull();
        result.Canceled.Should().BeFalse();
        result.Data.Should().Be(new StorageFolderSelection("test", ""));
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden, "Parent")]
    [InlineData(HttpStatusCode.NotFound, "Parent")]
    [InlineData(HttpStatusCode.ServiceUnavailable, "Parent")]
    [InlineData(HttpStatusCode.ServiceUnavailable, "")]
    public async Task Retry_AfterFolderBecomesAccessible_OpensTheFailedFolder(HttpStatusCode failure, string failedPath)
    {
        await using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddMudServices();
        var api = new RecoveringStorageApi { Failure = failure, FailurePath = failedPath };
        context.Services.AddSingleton<IStorageApi>(api);
        var provider = context.Render<MudDialogProvider>();
        var dialogs = context.Services.GetRequiredService<IDialogService>();
        await provider.InvokeAsync(() => dialogs.ShowAsync<StorageFolderPickerDialog>(string.Empty));
        if (failedPath != "")
        {
            await provider.WaitForAssertionAsync(() => provider.FindAll("[role='option']")
                .Should().ContainSingle(element => element.TextContent.Trim() == "Parent"));
            await provider.FindAll("[role='option']").Single(element => element.TextContent.Trim() == "Parent")
                .ClickAsync(new() { Detail = 1 });
        }
        await provider.WaitForAssertionAsync(() => provider.Markup.Should().Contain("Couldn't open this folder"));

        api.Failure = null;
        await provider.FindAll("button").Single(element => element.TextContent.Trim() == "Retry")
            .ClickAsync(new());

        api.Requests.Should().Equal(failedPath == "" ? ["", ""] : ["", "Parent", "Parent"]);
        await provider.WaitForAssertionAsync(() =>
        {
            provider.Markup.Should().NotContain("Couldn't open this folder");
            provider.FindAll("[role='option']").Should()
                .ContainSingle(element => element.TextContent.Trim() == (failedPath == "" ? "Parent" : "Child"));
        });
    }

    private sealed class RecoveringStorageApi : IStorageApi
    {
        public HttpStatusCode? LocationFailure { get; set; }
        public int LocationRequests { get; private set; }
        public HttpStatusCode? Failure { get; set; }
        public required string FailurePath { get; init; }
        public List<string> Requests { get; } = [];

        public async Task<IApiResponse<GetStorageLocationsResponse>> GetStorageLocationsAsync(CancellationToken cancellationToken = default)
        {
            LocationRequests++;
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();
            return new ApiResponse<GetStorageLocationsResponse>(new HttpResponseMessage(LocationFailure ?? HttpStatusCode.OK)
                    { RequestMessage = new HttpRequestMessage(HttpMethod.Get, "http://localhost/api/storage/locations") },
                    new GetStorageLocationsResponse([new("test", "Test storage", true)]), new RefitSettings());
        }

        public async Task<IApiResponse<GetDirectoriesResponse>> GetDirectoriesAsync(
            string locationId, string? relativePath = null, CancellationToken cancellationToken = default)
        {
            Requests.Add(relativePath ?? "");
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();
            return new ApiResponse<GetDirectoriesResponse>(
                new HttpResponseMessage(relativePath == FailurePath && Failure is { } failure ? failure : HttpStatusCode.OK)
                { RequestMessage = new HttpRequestMessage(HttpMethod.Get, "http://localhost/api/storage/locations/test/directories") },
                new GetDirectoriesResponse(string.IsNullOrEmpty(relativePath)
                    ? [new("Parent", "Parent")]
                    : [new("Child", "Parent/Child")]), new RefitSettings());
        }
    }
}
