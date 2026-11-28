using Storage.Contracts.Features;

namespace Storage.Frontend.Features.FolderPicker;

internal closed record class StorageFolderState(IReadOnlyList<StorageLocationResponse> Locations)
{
    internal sealed record LoadingLocations() : StorageFolderState([]);

    internal sealed record LocationsFailed() : StorageFolderState([]);

    internal sealed record NoAvailableLocations(IReadOnlyList<StorageLocationResponse> Locations)
        : StorageFolderState(Locations);

    internal sealed record LoadingFolder(IReadOnlyList<StorageLocationResponse> Locations, FolderTarget Target)
        : StorageFolderState(Locations);

    internal sealed record FolderFailed(IReadOnlyList<StorageLocationResponse> Locations, FolderTarget Target)
        : StorageFolderState(Locations);

    internal sealed record Browsing(
        IReadOnlyList<StorageLocationResponse> Locations,
        FolderTarget Target,
        IReadOnlyList<StorageDirectoryResponse> Directories) : StorageFolderState(Locations);

    internal sealed record FolderTarget(StorageLocationResponse Location, string RelativePath);
}
