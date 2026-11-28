using Frontend.Shared;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Storage.Contracts.Features;
using Storage.Frontend.Api;
using static Storage.Frontend.Features.FolderPicker.StorageFolderState;

namespace Storage.Frontend.Features.FolderPicker;

public partial class StorageFolderPickerDialog : ComponentBase
{
    [CascadingParameter]
    public required IMudDialogInstance MudDialog { get; set; }
    
    [Inject] public required IStorageApi StorageApi { get; init; }

    private StorageFolderState State { get; set; } = new LoadingLocations();
    private bool IsLoading => State is LoadingLocations or LoadingFolder;

    private FolderTarget? Target => State switch
    {
        LoadingLocations or LocationsFailed or NoAvailableLocations => null,
        LoadingFolder loading => loading.Target,
        FolderFailed failed => failed.Target,
        Browsing browsing => browsing.Target
    };

    private string? SelectedPath => State is Browsing browsing
        ? $"{browsing.Target.Location.DisplayName}/{browsing.Target.RelativePath}"
        : null;

    private IReadOnlyList<BreadcrumbItem> DirBreadcrumbs
    {
        get
        {
            if (Target is not { } target)
                return [];

            var segments = target.RelativePath.Split(
                '/', StringSplitOptions.RemoveEmptyEntries);

            var items = new List<BreadcrumbItem>
            {
                new(
                    target.Location.DisplayName,
                    href: "",
                    disabled: segments.Length == 0,
                    icon: AppIcons.Storage)
            };

            var path = "";

            for (var i = 0; i < segments.Length; i++)
            {
                path = path.Length == 0
                    ? segments[i]
                    : $"{path}/{segments[i]}";

                items.Add(new BreadcrumbItem(
                    segments[i],
                    href: path,
                    disabled: i == segments.Length - 1));
            }

            return items;
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
        {
            return;
        }

        await LoadStorageLocationsAsync();
        await InvokeAsync(StateHasChanged);
    }

    private async Task LoadStorageLocationsAsync()
    {
        State = new LoadingLocations();
        using var response = await StorageApi.GetStorageLocationsAsync();
        if (!response.IsSuccessfulWithContent)
        {
            State = new LocationsFailed();
            return;
        }

        var locations = response.Content.Locations
            .OrderBy(location => location.DisplayName, StringComparer.CurrentCulture)
            .ThenBy(location => location.IsAvailable)
            .ToList();
        var selectedLocation = locations.FirstOrDefault(location => location.IsAvailable);
        if (selectedLocation is null)
        {
            State = new NoAvailableLocations(locations);
            return;
        }

        await LoadFolderAsync(locations, new FolderTarget(selectedLocation, ""));
    }

    private void Cancel() => MudDialog.Cancel();

    private void Confirm()
    {
        if (State is Browsing browsing)
            MudDialog.Close(DialogResult.Ok(new StorageFolderSelection(
                browsing.Target.Location.Id, browsing.Target.RelativePath)));
    }

    private Task OnStorageLocationChangedAsync(StorageLocationResponse? location) =>
        !IsLoading && location is { IsAvailable: true }
            ? LoadFolderAsync(State.Locations, new FolderTarget(location, ""))
            : Task.CompletedTask;

    private Task NavigateToDirectory(string? relativePath) =>
        !IsLoading && Target is { } target
            ? LoadFolderAsync(State.Locations, target with { RelativePath = relativePath ?? "" })
            : Task.CompletedTask;

    private async Task LoadFolderAsync(IReadOnlyList<StorageLocationResponse> locations, FolderTarget target)
    {
        State = new LoadingFolder(locations, target);
        using var response = await StorageApi.GetDirectoriesAsync(target.Location.Id, target.RelativePath);
        State = response.IsSuccessfulWithContent
            ? new Browsing(locations, target, response.Content.Directories)
            : new FolderFailed(locations, target);
    }

    private Task Retry() => State switch
    {
        LocationsFailed => LoadStorageLocationsAsync(),
        FolderFailed failed => LoadFolderAsync(failed.Locations, failed.Target),
        LoadingLocations or NoAvailableLocations or LoadingFolder or Browsing => Task.CompletedTask
    };
}
