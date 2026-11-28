using System.ComponentModel;
using Frontend.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using Storage.Contracts.Features;
using Storage.Frontend.Api;

namespace Storage.Frontend.Features.FolderPicker;

public partial class StorageFolderPickerDialog : ComponentBase
{
    [CascadingParameter]
    public required IMudDialogInstance MudDialog { get; set; }
    
    [Inject] public required IStorageApi StorageApi { get; init; }

    private bool IsLoading { get; set; }
    private string? Error { get; set; }
    private IReadOnlyList<StorageLocationResponse> StorageLocations { get; set; } = [];
    private StorageLocationResponse? SelectedStorageLocation { get; set; }
    private IReadOnlyList<StorageDirectoryResponse> Directories { get; set; } = [];
    private string CurrentRelativePath { get; set; } = "";
    private string RequestedRelativePath { get; set; } = "";
    private string? SelectedPath => SelectedStorageLocation is null ? null : $"{SelectedStorageLocation.DisplayName}/{CurrentRelativePath}";

    private IReadOnlyList<BreadcrumbItem> DirBreadcrumbs
    {
        get
        {
            if (SelectedStorageLocation is null)
                return [];

            var segments = CurrentRelativePath.Split(
                '/', StringSplitOptions.RemoveEmptyEntries);

            var items = new List<BreadcrumbItem>
            {
                new(
                    SelectedStorageLocation.DisplayName,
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
        try
        {
            IsLoading = true;
            Error = null;
            var storageLocationResponse = await StorageApi.GetStorageLocationsAsync();
            if (storageLocationResponse.IsSuccessfulWithContent)
            {
                StorageLocations = storageLocationResponse.Content.Locations.OrderBy(l => l.DisplayName,
                        StringComparer.CurrentCulture)
                    .ThenBy(l => l.IsAvailable)
                    .ToList();
        
                SelectedStorageLocation = StorageLocations.FirstOrDefault(location => location.IsAvailable);
                await OnStorageLocationChangedAsync();
                
                return;
            }

            Error = storageLocationResponse.ReasonPhrase;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void Cancel() => MudDialog.Cancel();

    private void Confirm()
    {
        if (SelectedStorageLocation is null)
        {
            // pop snackbar?
            return;
        }
        
        MudDialog.Close(DialogResult.Ok(new StorageFolderSelection(SelectedStorageLocation.Id, CurrentRelativePath)));
    }

    private async Task OnStorageLocationChangedAsync()
    {
        CurrentRelativePath = "";
        Directories = [];

        if (SelectedStorageLocation is not null)
        {
            await NavigateToDirectory("");
        }
        
    }

    private async Task NavigateToDirectory(string? relativePath)
    {
        if (SelectedStorageLocation is null)
            return;

        try
        {
            IsLoading = true;
            relativePath ??= "";
            RequestedRelativePath = relativePath;
            Error = null;
            var response = await StorageApi.GetDirectoriesAsync(
                SelectedStorageLocation.Id, relativePath);

            if (response.IsSuccessfulWithContent)
            {
                CurrentRelativePath = relativePath;
                Directories = response.Content.Directories;
                
                return;
            }
            
            Error = response.ReasonPhrase;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private Task Retry()
    {
        return SelectedStorageLocation is null
            ? LoadStorageLocationsAsync()
            : NavigateToDirectory(RequestedRelativePath);
    }
}
